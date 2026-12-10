namespace TourCore.Contracts.Transfers.TransferDirections;

public class CreateTransferDirectionRequest
{
    public string Name { get; set; }
}

public sealed class UpdateTransferDirectionRequest : CreateTransferDirectionRequest
{
    public long Revision { get; set; }
}
