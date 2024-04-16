using System.Text;

namespace TEO.Models
{
    public class RichTextSearch
    {
        public Guid Gkey { get; set; }
        public string? Id { get; set; } = null!;
        public string? Field { get; set; } = null!;
        public string? Value { get; set; } = null!;


        public RichTextSearch(Guid _gkey, string _id, string _field, string _value)
        {
            Gkey = _gkey;
            Id = _id;
            Field = _field;
            Value = _value;
        }

        public RichTextSearch()
        {

        }
    }
}
