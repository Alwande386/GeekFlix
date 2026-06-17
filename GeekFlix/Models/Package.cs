using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace GeekFlix.Models
{
	public class Package
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int pack_Id { get; set; }
		[Required]
		[StringLength(100)]
		public string Pack_Name { get; set; }
	}
}