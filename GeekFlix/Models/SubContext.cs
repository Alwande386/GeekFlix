using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace GeekFlix.Models
{
	public class SubContext: DbContext
	{
		public SubContext(): base("Geek")
		{

		}

		public virtual DbSet<Package> Packages { get; set; }
		public virtual DbSet<Subscriber> Subscribers { get; set; }
	}
}