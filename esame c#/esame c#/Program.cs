using esame_c_.classi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

var dottori = new List<Dottore>
{
    new Dottore
    {
        Id = 1,
        Nome = "Dott. Rossi",
        Specializzazione = "Cardiologia",
        Pazienti = new List<Paziente>
        {
            new Paziente { Id = 1, Nome = "Mario Bianchi", Eta = 45, DottoreId = 1 },
            new Paziente { Id = 2, Nome = "Lucia Verdi", Eta = 30, DottoreId = 1 }
        }
    },
    new Dottore
    {
        Id = 2,
        Nome = "Dott.ssa Neri",
        Specializzazione = "Dermatologia",
        Pazienti = new List<Paziente>
        {
            new Paziente { Id = 3, Nome = "Paolo Gialli", Eta = 25, DottoreId = 2 }
        }
    }
};

var pazienti = dottori.SelectMany(d => d.Pazienti).ToList();

app.MapGet("/api/dottori", () => dottori);

app.MapGet("/api/dottori/{id}", (int id) =>
    dottori.FirstOrDefault(d => d.Id == id)
);

app.MapPost("/api/dottori", (Dottore dottore) =>
{
    if (string.IsNullOrWhiteSpace(dottore.Nome))
        return Results.BadRequest("Errore: nome obbligatorio.");
    if (string.IsNullOrWhiteSpace(dottore.Specializzazione))
        return Results.BadRequest("Errore: specializzazione obbligatoria.");

    dottore.Id = dottori.Max(d => d.Id) + 1;
    dottori.Add(dottore);

    return Results.Ok(new { Messaggio = "Dottore aggiunto!", Dottore = dottore });
});

app.MapPut("/api/dottori/{id}", (int id, Dottore update) =>
{
    var dottore = dottori.FirstOrDefault(d => d.Id == id);
    if (dottore is null) return Results.NotFound("Dottore non trovato.");

    if (string.IsNullOrWhiteSpace(update.Nome))
        return Results.BadRequest("Errore: nome obbligatorio.");
    if (string.IsNullOrWhiteSpace(update.Specializzazione))
        return Results.BadRequest("Errore: specializzazione obbligatoria.");

    dottore.Nome = update.Nome;
    dottore.Specializzazione = update.Specializzazione;

    return Results.Ok(new { Messaggio = "Dottore aggiornato!", Dottore = dottore });
});

app.MapDelete("/api/dottori/{id}", (int id) =>
{
    var dottore = dottori.FirstOrDefault(d => d.Id == id);
    if (dottore is null) return Results.NotFound("Dottore non trovato.");

    dottori.Remove(dottore);
    return Results.Ok(new { Messaggio = "Dottore eliminato!" });
});

app.MapGet("/api/pazienti", () => pazienti);

app.MapGet("/api/pazienti/{id}", (int id) =>
    pazienti.FirstOrDefault(p => p.Id == id)
);

app.MapPost("/api/pazienti", (Paziente paziente) =>
{
    if (string.IsNullOrWhiteSpace(paziente.Nome))
        return Results.BadRequest("Errore: nome obbligatorio.");
    if (paziente.Eta <= 0)
        return Results.BadRequest("Errore: età deve essere > 0.");
    if (!dottori.Any(d => d.Id == paziente.DottoreId))
        return Results.BadRequest("Errore: dottore non trovato.");

    paziente.Id = pazienti.Max(p => p.Id) + 1;
    pazienti.Add(paziente);

    var dottore = dottori.First(d => d.Id == paziente.DottoreId);
    dottore.Pazienti.Add(paziente);

    return Results.Ok(new { Messaggio = "Paziente aggiunto!", Paziente = paziente });
});

app.MapPut("/api/pazienti/{id}", (int id, Paziente update) =>
{
    var paziente = pazienti.FirstOrDefault(p => p.Id == id);
    if (paziente is null) return Results.NotFound("Paziente non trovato.");

    if (string.IsNullOrWhiteSpace(update.Nome))
        return Results.BadRequest("Errore: nome obbligatorio.");
    if (update.Eta <= 0)
        return Results.BadRequest("Errore: età deve essere > 0.");
    if (!dottori.Any(d => d.Id == update.DottoreId))
        return Results.BadRequest("Errore: dottore non trovato.");

    paziente.Nome = update.Nome;
    paziente.Eta = update.Eta;
    paziente.DottoreId = update.DottoreId;

    return Results.Ok(new { Messaggio = "Paziente aggiornato!", Paziente = paziente });
});

app.MapDelete("/api/pazienti/{id}", (int id) =>
{
    var paziente = pazienti.FirstOrDefault(p => p.Id == id);
    if (paziente is null) return Results.NotFound("Paziente non trovato.");

    pazienti.Remove(paziente);

    var dottore = dottori.FirstOrDefault(d => d.Id == paziente.DottoreId);
    dottore?.Pazienti.Remove(paziente);

    return Results.Ok(new { Messaggio = "Paziente eliminato!" });
});

app.MapGet("/api/dottori/{id}/pazienti", (int id) =>
{
    var dottore = dottori.FirstOrDefault(d => d.Id == id);
    return dottore is not null ? dottore.Pazienti : new List<Paziente>();
});

app.Run();
                                                                                                                                                                                    