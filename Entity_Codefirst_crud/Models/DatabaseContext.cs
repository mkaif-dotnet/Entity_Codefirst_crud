using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Entity_Codefirst_crud.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() : base("kbc")
        {

        }
        public DbSet<tblUser> tblUsers { get; set; }

    }
}