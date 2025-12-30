using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace SchoolWinForm.NewFolder1
{
    public partial class SchoolModels : DbContext
    {
        public SchoolModels()
            : base("name=SchoolModels")
        {
        }

        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
