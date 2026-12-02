namespace Presentacion;
// Archivo local de desarrollo, no se publica ni se registra en Git.
public static class LocalEnv
{
    public static void Load(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment()) return;
        var path=Path.Combine(builder.Environment.ContentRootPath,".env");
        if(!File.Exists(path)) return;
        var values=new Dictionary<string,string?>();
        var allowed=new HashSet<string>{"Smtp:Email","Smtp:Password","Seed:AdminEmail","Seed:AdminPassword","ConnectionStrings:DefaultConnection","App:BaseUrl"};
        foreach(var line in File.ReadLines(path)){
            var text=line.Trim(); if(text.Length==0||text.StartsWith('#')) continue;
            var split=text.IndexOf('='); if(split<=0) continue;
            var key=text[..split].Trim().Replace("__",":");
            if(!allowed.Contains(key)) continue;
            var value=text[(split+1)..].Trim();
            if(value.Length>0) values[key]=value;
        }
        builder.Configuration.AddInMemoryCollection(values);
        builder.Configuration.AddEnvironmentVariables();
    }
}
