global using ExapmleProject.DBContext;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers(options =>
{
});
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


string DefaultConnectionString = builder.Configuration.GetConnectionString("LocalConnectionString");
builder.Services.AddDbContext<MyDataBase>((s, options) =>
{
    options.EnableSensitiveDataLogging();
    options.UseSqlServer(DefaultConnectionString);
});

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultChallengeScheme = null;
//});
//builder.Services.AddAuthentication()
//    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationScema>("Basic", null);
/*builder.Services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidIssuer = p["JWT:Issuer"],
            ValidateAudience = true,
            ValidAudience = p["JWT:audience"],
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(p["JWT:key"])),
        };
    });*/


//builder.Services.AddScoped<AuthorizationActionFi_ter>();
builder.Services.AddCors(p =>
{
    p.AddPolicy("AllowAll", l =>
    {
        l.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}
app.UseExceptionHandler("/Error");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowAll");
//app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
