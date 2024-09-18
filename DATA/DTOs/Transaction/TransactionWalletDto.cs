namespace Deli.DATA.DTOs;

public class TransactionWalletDto
{
    public Guid? OwnerId { get; set; }
    public OwnerDto Owner { get; set; }
    public string? WalletName { get; set; }
}