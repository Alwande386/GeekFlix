using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeekFlix.Models
{
	public class Subscriber
	{
		[Key]
		[Required]
		[MinLength(3),MaxLength(3)]
		public string Sub_Id { get; set; }
		[Required]
		public string Sub_Name { get; set; }
		[Required]
		public string Sub_Email { get; set; }
		public int Months_Sub { get; set; }
		public double Sub_Fees { get; set; }

		public Package Packages { get; set; }
		public virtual int pack_Id{get; set; }

		public string GetPackageName()
		{
			SubContext db = new SubContext();
			var Pack_Name = (from d in db.Packages
							 where d.pack_Id==pack_Id
							 select d.Pack_Name).Single();
			return Pack_Name;
		}

		public double CalculateFees()
		{
			double fees = 0;
			if(GetPackageName()=="Standard")
			{
				fees = Months_Sub * 80.00;
			}
			else if (GetPackageName() == "Standard")
            {
				fees = Months_Sub * 150.00;
            }
			return fees;
        }
	}
}