using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Data;
using SakilaApp.Models;
using Microsoft.AspNetCore.Authorization;


namespace SakilaApp.Controllers
{

    public class FilmsController : Controller
    {
        private readonly SakilaContext _context;

        public FilmsController(SakilaContext context)
        {
            _context = context;
        }

        // GET: Films
        /* public async Task<IActionResult> Index()
        {
            var sakilaContext = _context.Films.Include(f => f.Language).Include(f => f.OriginalLanguage);
            return View(await sakilaContext.ToListAsync());
        } */
        //Rental duration >= a 7
        /*public async Task<IActionResult> Index()
        {
            var sakilaContext = _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .Where(f => f.RentalDuration >= 6)
                .OrderByDescending(f => f.RentalDuration); 

            return View(await sakilaContext.ToListAsync());
        }
        */
        //Ver una pelicula que dure entre hora y media y 2 horas
        /*public async Task<IActionResult> Index()
        {
            var sakilaContext = _context.Films.Include(f => f.Language).Include(f => f.OriginalLanguage)
            .where(p => p.Length >= 90 && p.Length <= 120 && )
            .OrderByDescending(p => p.Length);
            return View(await sakilaContext.ToListAsync());
        }*/

        //Pelicula que sea de drama que es su descripción tenga drama
        /*public async Task<IActionResult> Index()
        {
            const string palabra= "drama";
            var sakilaContext = _context.Films.Include(f => f.Language).Include(f => f.OriginalLanguage)
            .Where(f => EF.Functions.ILike(f.Description, $"%{palabra}%"));

            return View(await sakilaContext.ToListAsync());
        }*/

        //Costo de reemplazo mayor a 20
        /*public async Task<IActionResult> Index()
        {
            var sakilaContext = _context.Films.Include(f => f.Language).Include(f => f.OriginalLanguage)
            .Where(f => f.ReplacementCost > 20);

            return View(await sakilaContext.ToListAsync());
        } */

        //Cuantas películas existe en cada categoría
        //Peliculas que inicien con A
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.StartsWith("A"))
                .ToListAsync();

            return View(peliculas);
        }*/
        //Peliculas que terminen con A


        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)           
                .Include(f => f.OriginalLanguage)
                .Where(f => f.ReplacementCost >= 25.50m)
                .ToListAsync();


            return View(peliculas);
        } */

        //5 actores siguientes despues del primer que iniciane con N o terminaa con N ordenado alfabeticamente por apellido
        // 5 actores siguientes después del primero que comience o termine con 'N', ordenado alfabéticamente por apellido
        /* public async Task<IActionResult> Index()
        {
            var primerActor = await _context.Actors
                .Where(a => a.FirstName.StartsWith("N") || a.FirstName.EndsWith("N"))
                .OrderBy(a => a.LastName)
                .FirstOrDefaultAsync();

            if (primerActor == null)
            {

                return View(new List<Actor>());
            }

            var actores = await _context.Actors
                .Where(a => a.LastName.CompareTo(primerActor.LastName) > 0 ||
                            (a.LastName == primerActor.LastName && a.ActorId > primerActor.ActorId))
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .Take(5)
                .ToListAsync();

            return View(actores);
        } */
        //Join
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.Languages,
                    film => film.LanguageId,
                    language => language.LanguageId,
                    (film, language) => new {film, language})
                .Where(x => x.language.Name == "English")
                .OrderBy(f => f.film.Title)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        } */
        //Doble join
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.FilmCategories,
                    film => film.FilmId,
                    filmCategory => filmCategory.FilmId,
                    (film, filmCategory) => new { film, filmCategory })
                .Join(_context.Categories,
                    temp => temp.filmCategory.CategoryId,
                    category => category.CategoryId,
                    (temp, category) => new { temp.film, category })
                .Where(x => x.category.Name == "Action")
                .OrderBy(x => x.film.Title)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        } */
        //Join tomando solo los 10 primeros
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.FilmCategories,
                    film => film.FilmId,
                    filmCategory => filmCategory.FilmId,
                    (film, filmCategory) => new { film, filmCategory })

                .Join(_context.Categories,
                    temp => temp.filmCategory.CategoryId,
                    category => category.CategoryId,
                    (temp, category) => new { temp.film, category })
                .Where(x => x.category.Name == "Drama")
                .OrderByDescending(x => x.film.Length)
                .Take(10)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        }
            */
        //Mostrar las películas cuyo idioma sea English y cuyo título empiece con la letra A, ordenadas alfabéticamente por título.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.Languages,
                    film => film.LanguageId,
                    language => language.LanguageId,
                    (film, language) => new { film, language })
                .Join(_context.FilmCategories,
                    temp => temp.film.FilmId,
                    filmCategory => filmCategory.FilmId,
                    (temp, filmCategory) => new { temp.film, temp.language, filmCategory })
                .Join(_context.Categories,
                    temp => temp.filmCategory.CategoryId,
                    category => category.CategoryId,
                    (temp, category) => new { temp.film, temp.language, category })
                .Where(x => x.language.Name == "English" && x.category.StartsWith("A"))
                .OrderBy(x => x.film.Title)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        } */
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.Languages,
                    film => film.LanguageId,
                    language => language.LanguageId,
                    (film, language) => new { film, language })
                .Where(x => x.language.Name == "English"
                        && x.film.Title.StartsWith("A"))
                .OrderByDescending(x => x.film.RentalRate)
                .Take(5)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        } */

       /*  public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .OrderBy(f => f.Title)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 primeras películas ordenadas alfabéticamente por título.
        /*  public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 5 películas más largas registradas.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .OrderByDescending(f => f.Length)
                .Take(5)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 películas cuyo título contenga la palabra LOVE.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.Contains("LOVE"))
                .OrderByDescending(f => f.Length)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 películas cuyo título empiece con la letra A.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.StartsWith("A"))
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 películas cuyo título termine con la letra N.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.EndsWith("N"))
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 películas cuyo título empiece con A o termine con N.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Where(f => f.Title.StartsWith("A") || f.Title.EndsWith("N"))
                .OrderBy(f => f.Title)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        }  */
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 primeras películas cuyo idioma sea English.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Where(f => f.Language.Name == "English")
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 10 primeras películas cuyo idioma sea English y cuyo título empiece con A.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Where(f => f.Language.Name == "English" && f.Title.StartsWith("A"))
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 5 películas más largas cuyo idioma sea English.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.Language)
                .Where(f => f.Language.Name == "English" && f.Title.StartsWith("A"))
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        
        
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.FilmCategories)
                .ThenInclude(fc => fc.Category)
                .Where(f => f.FilmCategories.name == "Action")
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        ////Mostrar las 10 películas pertenecientes a la categoría Action.
       /*  public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.FilmCategories)
                    .ThenInclude(fc => fc.Category)
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Action"))
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 5 películas más largas de la categoría Drama.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.FilmCategories)
                    .ThenInclude(fc => fc.Category)
                .Where(f => f.FilmCategories.Any(fc => fc.Category.Name == "Drama") && f.Length > 120)
                .Take(5)
                .ToListAsync();

            return View(peliculas);
        } */
        //Mostrar las 5 películas de la categoría Comedy cuyo actor tenga un apellido que empiece con la letra B.
        /* public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Include(f => f.FilmCategories)
                    .ThenInclude(fc => fc.Category)
                .Include(f => f.FilmActors)
                    .ThenInclude(fa => fa.Actor)
                .Where(f =>
                    f.FilmCategories.Any(fc => fc.Category.Name == "Comedy") &&
                    f.FilmActors.Any(fa => fa.Actor.LastName.StartsWith("B"))
                )
                .Take(5)
                .ToListAsync();

            return View(peliculas);
        } */
        /* public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(f => f.Title.Contains(buscar));
            }

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            return View(peliculas);
        } */
        //Buscar por título y duración mínima
        /* public async Task<IActionResult> Index(string? buscar, int? duracionMinima)
        {
            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(f => f.Title.Contains(buscar));
            }

            if (duracionMinima.HasValue)
            {
                consulta = consulta.Where(f => f.Length >= duracionMinima.Value);
            }

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.DuracionMinima = duracionMinima;

            return View(peliculas);
        } */

        public async Task<IActionResult> Index(
            string? buscar,
            int? duracionMinima,
            int pagina = 1)
        {
            int tamanioPagina = 10;

            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(f => f.Title.Contains(buscar));
            }

            if (duracionMinima.HasValue)
            {
                consulta = consulta.Where(f => f.Length >= duracionMinima.Value);
            }

            int totalRegistros = await consulta.CountAsync();

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.DuracionMinima = duracionMinima;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);

            return View(peliculas);
        }
        // GET: Films/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);
            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        // GET: Films/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            return View();
        }

        // POST: Films/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (ModelState.IsValid)
            {
                _context.Add(film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films.FindAsync(id);
            if (film == null)
            {
                return NotFound();
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // POST: Films/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (id != film.FilmId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(film);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FilmExists(film.FilmId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);
            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        // POST: Films/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                _context.Films.Remove(film);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FilmExists(int id)
        {
            return _context.Films.Any(e => e.FilmId == id);
        }
    }
}
