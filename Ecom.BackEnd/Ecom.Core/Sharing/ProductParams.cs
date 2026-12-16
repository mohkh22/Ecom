namespace Ecom.Core.Sharing
{
    public class ProductParams
    {
        public string Sort { get; set; } = String.Empty; 
        public int? CategoryId { get; set; }

        public string Search { get; set; } = String.Empty; 

        private int _pageSize =6 ;
       
        public int PageNumber { get; set; } = 1;

        public int PageSize {
            get => _pageSize;
            set
            {
                if (value > 6 || value < 1)
                {
                    _pageSize = 6;
                }
                else
                {
                    _pageSize = value;
                }
            }
        }
    }
}
