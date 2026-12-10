namespace TourCore.Application.Finance.Rates.Commands
{
    public class UpdateRateCommand
    {
        public int Id { get; set; }

        public long ExpectedRevision { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string IsoCode { get; set; }

        public bool IsMain { get; set; }

        public bool IsNational { get; set; }

        public bool ShowInSearch { get; set; }

        public byte[] Symbol { get; set; }
    }
}
