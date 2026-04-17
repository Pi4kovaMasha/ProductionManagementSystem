namespace ProductionManagementSystem.Repositories
{
    public static class DbContextFactory
    {
        public static ProductionManagementDBEntities Create()
        {
            var context = new ProductionManagementDBEntities();
            context.Configuration.LazyLoadingEnabled = false;
            context.Configuration.ProxyCreationEnabled = false;
            return context;
        }
    }
}
