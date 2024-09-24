using System.Diagnostics;
using System.Runtime.InteropServices.JavaScript;
using AutoMapper;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Cart;
using Deli.Entities;
using Deli.Interface;
using Deli.Repository;
using Microsoft.EntityFrameworkCore;

namespace Deli.Services
{
    public interface ICartService
    {
        Task<(CartDto? data,String? error)> GetMyCart(Guid userId,string language);
        Task<(string? message, string? error)> AddToCart(Guid userId, CartForm cartForm, string language);

        Task<(CartUpdate? cartUpdate, string? error)> DeleteFromCart(Guid userId, Guid cartId, int quantity, string language);
        Task<(CartUpdate? cartUpdate, string? error)> UpdateQuantity(Guid userId, Guid itemId, int quantity, string language);
    }
    
    public class CartService : ICartService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;
        private readonly IMapper _mapper;
        
        public CartService(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }
        public async Task<(CartDto? data, string? error)> GetMyCart(Guid userId, string language)
        {
            var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم", language));
            
            var (carts,totalCount) = await _repositoryWrapper.Cart.GetAll<CartDto>(
                x => x.UserId == userId
            );
            if (carts == null || !carts.Any())
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("Cart not found", "لم يتم العثور على السلة", language));
            }
            //total price
            var cart = carts.FirstOrDefault();
            cart.TotalPrice = 0;
            
                    foreach (var cartorderdto in cart.CartOrderDto)
                    {
                        var item = await _repositoryWrapper.Item.Get(i => i.Id == cartorderdto.ItemId);
                        var package = await _repositoryWrapper.Package.Get(i => i.Id == cartorderdto.ItemId, i => i.Include(x => x.Items));
                        if (item == null && package == null)
                        {
                           continue;
                        }

                        if (item != null)
                        {
                            var date = DateTime.Now;
                            var sale = await _repositoryWrapper.Sale.Get(s =>
                                s.ItemId == item.Id && date >= s.StartDate && date <= s.EndDate);
                            if (sale != null)
                            {
                                item.Price = sale.SalePrice;
                                cartorderdto.Price = sale.SalePrice;
                                cartorderdto.Discount = sale.SalePercintage;
                            }
                            if(cartorderdto.Quantity!=0)
                            cart.TotalPrice = cart.TotalPrice+ (decimal)(item.Price * cartorderdto.Quantity);
                            cartorderdto.Name = ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
                            cartorderdto.MaxQuantity = (int)item.AvailableQuantity;
                        }
                        else
                        {   
                            if(cartorderdto.Quantity!=0)
                                cartorderdto.MaxQuantity = (int)package.Items.Min(x => x.AvailableQuantity);
                            cart.TotalPrice = cart.TotalPrice + (decimal)(package.Price * cartorderdto.Quantity);
                            cartorderdto.Name = ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
                        }
                        
                      
                    }
                    
            return (cart, null);
        }
        public async Task<(string? message, string? error)> AddToCart(Guid userId, CartForm cartForm,string language)
        {
            var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم", language));

            var cart = await _repositoryWrapper.Cart.Get(x => x.UserId == userId, i => i.Include(x => x.ItemOrders));
            if (cart == null)
            {
                cart = new Cart()
                {
                    UserId = userId,
                    ItemOrders = new List<ItemOrder>()
                };
                await _repositoryWrapper.Cart.Add(cart);
            }
    
            foreach (var cartOrder in cartForm.OrderCarForm)
            {
                var product = await _repositoryWrapper.Item.Get(x => x.Id == cartOrder.ItemId);
                var package = await _repositoryWrapper.Package.Get(x => x.Id == cartOrder.ItemId, i => i.Include(x => x.Items));
              
                if (product == null && package == null)
                {
                    return (null,ErrorResponseException.GenerateLocalizedResponse("Product not found", "لم يتم العثور على المنتج", language));
                }

                if (product != null)
                {
                    // Check if the quantity is available
                    if (product.AvailableQuantity < cartOrder.Quantity)
                    {
                       return (null,
                                ErrorResponseException.GenerateLocalizedResponse("Quantity is not available for the product",
                                    "الكمية غير متوفرة للمنتج", language));
                    }

                    var cartProductEntity = await _repositoryWrapper.ItemOrder.Get(x =>
                        x.CartId == cart.Id && x.ItemId == cartOrder.ItemId);

                    if (cartProductEntity == null)
                    {
                        var newCartProduct = new ItemOrder()
                        {
                            CartId = cart.Id,
                            ItemId = cartOrder.ItemId,
                            Quantity = cartOrder.Quantity,

                        };
                        await _repositoryWrapper.ItemOrder.Add(newCartProduct);
                    }
                    else
                    {
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse("Product already exists in the cart",
                                "المنتج موجود بالفعل في السلة", language));
                    }
                }
                else
                {
                    foreach (var item in package.Items)
                    {
                        if (item.AvailableQuantity < cartOrder.Quantity)
                        {
                            return (null,
                                ErrorResponseException.GenerateLocalizedResponse(
                                    "Quantity is not available for  the package",
                                    "الكمية غير متوفرة للحزمة", language));
                        }
                    }

                    var cartProductEntity = await _repositoryWrapper.ItemOrder.Get(x =>
                            x.CartId == cart.Id && x.PackageId == package.Id);

                        if (cartProductEntity == null)
                        {
                            var newCartProduct = new ItemOrder()
                            {
                                CartId = cart.Id,
                                PackageId = package.Id,
                                Quantity = cartOrder.Quantity,
                                IsPackage = true

                            };
                            await _repositoryWrapper.ItemOrder.Add(newCartProduct);
                        }
                        else
                        {
                            return (null,
                                 ErrorResponseException.GenerateLocalizedResponse("Product already exists in the cart",
                                    "المنتج موجود بالفعل في السلة", language));
                        }
                    
                }

            }
            
    
            var result = await _repositoryWrapper.Cart.Update(cart);
            if (result == null)
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("Error in adding products to cart", "خطأ في اضافة المنتجات الى السلة", language));
            }
    
            return (ErrorResponseException.GenerateLocalizedResponse("Items added to cart","تمت اضافة المنتجات الى السلة",language), null);
        }

        public async Task<(CartUpdate? cartUpdate, string? error)> DeleteFromCart(Guid userId, Guid cartId, int quantity,
            string language)
        {
            var cart = await _repositoryWrapper.Cart.Get(x => x.UserId == userId, i => i.Include(x => x.ItemOrders));
            if (cart == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Cart not found", "لم يتم العثور على السلة",
                        language));
            }

            var item = await _repositoryWrapper.Item.GetIncludingDeleted(x => x.Id == cartId);
            var package = await _repositoryWrapper.Package.Get(x => x.Id == cartId, i => i.Include(x => x.Items));
            if (item == null && package == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Product not found", "لم يتم العثور على المنتج",
                        language));
            }

            if (package != null)
            {
                var cartProduct = cart.ItemOrders.FirstOrDefault(x => x.PackageId == cartId);
                if (cartProduct == null)
                {
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Product not found in the cart",
                            "لم يتم العثور على المنتج في السلة", language));
                }

                if (cartProduct.Quantity > quantity)
                {
                    cartProduct.Quantity -= quantity;
                    await _repositoryWrapper.ItemOrder.Update(cartProduct);
                }
                else
                {
                    await _repositoryWrapper.ItemOrder.Delete(cartProduct.Id);
                }
            }
            else
            {
                var cartProduct = cart.ItemOrders.FirstOrDefault(x => x.ItemId == cartId);
                if (cartProduct == null)
                {
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Product not found in the cart",
                            "لم يتم العثور على المنتج في السلة", language));
                }

                if (cartProduct.Quantity > quantity)
                {
                    cartProduct.Quantity -= quantity;
                    await _repositoryWrapper.ItemOrder.Update(cartProduct);
                }
                else
                {
                    await _repositoryWrapper.ItemOrder.Delete(cartProduct.Id);
                }
            }
            var (cartdto ,_error) = await GetMyCart(userId, language);
            if (_error != null)
            {
                return (null, _error);
            }


            var resault = new CartUpdate
            {
                Message = ErrorResponseException.GenerateLocalizedResponse("Product is removed from the cart",
                    "تم حف المنتج من السلة", language),
                Price = cartdto.TotalPrice
            };
            
            return (resault,null);

           
        }

        public async Task<(CartUpdate? cartUpdate, string? error)> UpdateQuantity(Guid userId, Guid itemId, int quantity,string language)
        {
            var cart = await _repositoryWrapper.Cart.Get(x => x.UserId == userId, i => i.Include(x => x.ItemOrders));
            if (cart == null)
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("Cart not found", "لم يتم العثور على السلة", language));
            }
            
            var cartProduct = cart.ItemOrders.FirstOrDefault(x => x.ItemId == itemId || x.PackageId == itemId);
            
            if (cartProduct == null)
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("Product not found in the cart", "لم يتم العثور على المنتج في السلة", language));
            }
            if(cartProduct.IsPackage==true)
            {
                var package = await _repositoryWrapper.Package.Get(x => x.Id == itemId, i => i.Include(x => x.Items));
                
                foreach (var item in package.Items)
                {
                    if (item.AvailableQuantity < quantity)
                    {
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse(
                                "Quantity is not available for  the package",
                                "الكمية غير متوفرة للحزمة", language));
                    }
                }
            }
            else
            {
                var product = await _repositoryWrapper.Item.Get(x => x.Id == itemId);
                if (product.AvailableQuantity < quantity)
                {
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Quantity is not available for the product",
                            "الكمية غير متوفرة للمنتج", language));
                }
            }
            
            cartProduct.Quantity = quantity;
            await _repositoryWrapper.ItemOrder.Update(cartProduct);
            var (cartdto ,_error) = await GetMyCart(userId, language);
            if (_error != null)
            {
                return (null, _error);
            }


            var resault = new CartUpdate
            {
                Message = ErrorResponseException.GenerateLocalizedResponse("Quantity updated successfully",
                    "تم تحديث الكمية بنجاح", language),
                Price = cartdto.TotalPrice
            };
            
            return (resault,null);
        }
        private async Task<decimal> GetDeliveryPrice(Guid? GovernorateId)
        {
            bool IsOuterDelivery = (await _repositoryWrapper.Inventory.Get(x => x.GovernorateId == GovernorateId)) == null;
            var appsetting = await _repositoryWrapper.Appsettings.GetAll();
            var defaultAppSetting = appsetting.data.FirstOrDefault() ?? throw new Exception("App settings not found.");
            var deliveryPrice = IsOuterDelivery ? defaultAppSetting.OtherGovernorateDeliveryPrice : defaultAppSetting.SameGovernorateDeliveryPrice;
            return deliveryPrice;
        }
    }
    
}

public class PdfService
{
    public void GeneratePdfFromHtml(string html, string outputPdfPath)
    {
        // Save the HTML to a temporary file
        var tempHtmlPath = Path.GetTempFileName() + ".html";
        File.WriteAllText(tempHtmlPath, html);

        // Set up the Wkhtmltopdf process
        var startInfo = new ProcessStartInfo
        {
            FileName = "wkhtmltopdf",
            Arguments = $"{tempHtmlPath} {outputPdfPath}",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        // Start the process
        using var process = Process.Start(startInfo);

        // Wait for the process to finish
        process.WaitForExit();

        // Clean up the temporary HTML file
        File.Delete(tempHtmlPath);
    }
    
}