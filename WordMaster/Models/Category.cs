namespace WordMaster.Models
{
    /// <summary>
    /// Kelime kategorisi (Seyahat, Teknoloji vb.)
    /// </summary>
    public class Category
    {
        public int CategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; }

        /// <summary>
        /// Bu kategorideki kelime sayısı (listelemede doldurulur)
        /// </summary>
        public int WordCount { get; set; }

        public const int NameMaxLength = 50;
        public const int DescriptionMaxLength = 200;

        /// <summary>
        /// Açılır listelerde kategori adının görünmesi için
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
