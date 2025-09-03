using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Entity_Codefirst_crud.Models
{
	public class tblUser
	{
        [Key]
		public int Uid { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
}