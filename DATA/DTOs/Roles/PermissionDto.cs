namespace Deli.DATA.DTOs.roles{
    public class MyAllPermissionsDto{
        public List<MyPermissionDto> Data { get; set; } = new List<MyPermissionDto>();
    }
   
    public class MyPermissionDto{
        public string Subject { get; set; }
        public List<Pdto> Actions {get; set;}
        
    }
    public class PermissionDto{
        public string Subject { get; set; }
        public List<ActionDetailDto> Actions {get; set;}
        
    }
    public class AllPermissionsDto{
        public List<PermissionDto> Data { get; set; } = new List<PermissionDto>();
    }
    public class Pdto
    {
        public Guid? Id { get; set; }

        public string? Action { get; set; }
    }

    public class ActionDetailDto{
        public Guid Id { get; set; }
        public string Action { get; set; }
    }
}