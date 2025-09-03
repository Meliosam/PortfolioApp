namespace PortfolioApp.Core.Entities;

public class About
{
    public string Name { get; set; } = "Gabriel Alves";
    public string Role { get; set; } = "Backend Developer & System Architect";
    public string Description { get; set; } = "Fullstack developer specializing in backend architecture and scalable, high-performance systems.";
}

public class Skill
{
    public string Name { get; set; }
    public string Category { get; set; } // Backend, Frontend, etc.
}

public class Project
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
}

public class Certification
{
    public string Title { get; set; }
    public string Issuer { get; set; }
    public DateTime Date { get; set; }
}

public class Experience
{
    public string Company { get; set; }
    public string Role { get; set; }
    public string Period { get; set; }
    public string Description { get; set; }
}
