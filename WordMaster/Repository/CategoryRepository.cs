using System.Data;
using WordMaster.Common;
using WordMaster.Models;

namespace WordMaster.Repository
{
    /// <summary>
    /// Categories tablosu (generic RepositoryBase üzerinden CRUD)
    /// </summary>
    public class CategoryRepository : RepositoryBase<Category, int>
    {
        protected override string TableName { get { return "dbo.Categories"; } }

        protected override string KeyColumn { get { return "CategoryID"; } }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT t.CategoryID, t.Name, t.Description,
                                (SELECT COUNT(*) FROM dbo.Words w WHERE w.CategoryID = t.CategoryID) AS WordCount
                         FROM dbo.Categories t";
            }
        }

        protected override string OrderBy { get { return "t.Name"; } }

        protected override Category Map(IDataRecord record)
        {
            return new Category
            {
                CategoryID = record.Get<int>("CategoryID"),
                Name = record.Get<string>("Name") ?? string.Empty,
                Description = record.Get<string>("Description"),
                WordCount = record.Get<int>("WordCount")
            };
        }

        public override int Insert(Category category)
        {
            category.CategoryID = Db.Scalar<int>(
                "INSERT INTO dbo.Categories (Name, Description) VALUES (@Name, @Description); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@Name", category.Name), Db.P("@Description", category.Description));
            return category.CategoryID;
        }

        public override void Update(Category category)
        {
            Db.Execute("UPDATE dbo.Categories SET Name = @Name, Description = @Description WHERE CategoryID = @Id",
                Db.P("@Name", category.Name), Db.P("@Description", category.Description), Db.P("@Id", category.CategoryID));
        }

        /// <summary>
        /// Kategori silinirken kelimeler silinmez, kategorisiz kalır (tek transaction)
        /// </summary>
        public override void Delete(int id)
        {
            Db.InTransaction((conn, tx) =>
            {
                using (var cmd = Db.CreateCommand("UPDATE dbo.Words SET CategoryID = NULL WHERE CategoryID = @Id", conn, tx, Db.P("@Id", id)))
                    cmd.ExecuteNonQuery();
                using (var cmd = Db.CreateCommand("DELETE FROM dbo.Categories WHERE CategoryID = @Id", conn, tx, Db.P("@Id", id)))
                    return cmd.ExecuteNonQuery();
            });
        }

        public bool NameExists(string name, int exceptId)
        {
            return Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Categories WHERE Name = @Name AND CategoryID <> @Id",
                Db.P("@Name", name), Db.P("@Id", exceptId)) > 0;
        }
    }
}
