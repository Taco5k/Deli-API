namespace Deli.Entities
{
    public class ShareHolder : WalletOwner
    {
      public ShareHolder()
      {
        OwnerType = WalletOwnerType.ShareHolder;
      }
      public string? PhoneNumber { get; set; }
     
    }
}
