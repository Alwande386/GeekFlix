namespace GeekFlix.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Alwande : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        pack_Id = c.Int(nullable: false, identity: true),
                        Pack_Name = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.pack_Id);
            
            CreateTable(
                "dbo.Subscribers",
                c => new
                    {
                        Sub_Id = c.String(nullable: false, maxLength: 3),
                        Sub_Name = c.String(nullable: false),
                        Sub_Email = c.String(nullable: false),
                        Months_Sub = c.Int(nullable: false),
                        Sub_Fees = c.Double(nullable: false),
                        pack_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Sub_Id)
                .ForeignKey("dbo.Packages", t => t.pack_Id, cascadeDelete: true)
                .Index(t => t.pack_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscribers", "pack_Id", "dbo.Packages");
            DropIndex("dbo.Subscribers", new[] { "pack_Id" });
            DropTable("dbo.Subscribers");
            DropTable("dbo.Packages");
        }
    }
}
