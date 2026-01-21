using MudBlazor.Services;
using StudentAssessment.Components;
using StudentAssessment.Services;
using StudentAssessment.Data;
using StudentAssessment.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices(config =>
{
    config.PopoverOptions.ThrowOnDuplicateProvider = false;
});

// Database connection factories (ODBC connections)
builder.Services.AddSingleton<IStudyPathDbConnectionFactory, StudyPathDbConnectionFactory>();
builder.Services.AddSingleton<IStudyPathAIConnectionFactory, StudyPathAIConnectionFactory>();
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

// Repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAssessmentRepository, AssessmentRepository>();
builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IQuestionBankRepository, QuestionBankRepository>();

// Application services
builder.Services.AddScoped<AssessmentService>();
builder.Services.AddScoped<AssessmentState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
