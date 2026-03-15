using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rafael_Vasconcelos_PB_TP5.Data;
using Rafael_Vasconcelos_PB_TP5.Models;

namespace Rafael_Vasconcelos_PB_TP5.Controllers
{
    public class MetaOrcamentoController : Controller
    {
        private readonly Contexto _context;

        public MetaOrcamentoController(Contexto context)
        {
            _context = context;
        }

        // GET: MetaOrcamento
        public async Task<IActionResult> Index()
        {
            var contexto = _context.MetasOrcamento.Include(m => m.Usuario).Include(m => m.CategoriaAlvo);
            return View(await contexto.ToListAsync());
        }

        // GET: MetaOrcamento/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metaOrcamento = await _context.MetasOrcamento
                .Include(m => m.Usuario)
                .Include(m => m.CategoriaAlvo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (metaOrcamento == null)
            {
                return NotFound();
            }

            return View(metaOrcamento);
        }

        // GET: MetaOrcamento/Create
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id");
            ViewData["CategoriaAlvoId"] = new SelectList(_context.Categorias, "Id", "Id");
            return View();
        }

        // POST: MetaOrcamento/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TetoMensal,CategoriaAlvoId,Id,Nome,ValorAlvo,Prazo,DataCriacao,UsuarioId")] MetaOrcamento metaOrcamento)
        {
            if (ModelState.IsValid)
            {
                metaOrcamento.Id = Guid.NewGuid();
                _context.Add(metaOrcamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", metaOrcamento.UsuarioId);
            ViewData["CategoriaAlvoId"] = new SelectList(_context.Categorias, "Id", "Id", metaOrcamento.CategoriaAlvoId);
            return View(metaOrcamento);
        }

        // GET: MetaOrcamento/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metaOrcamento = await _context.MetasOrcamento.FindAsync(id);
            if (metaOrcamento == null)
            {
                return NotFound();
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", metaOrcamento.UsuarioId);
            ViewData["CategoriaAlvoId"] = new SelectList(_context.Categorias, "Id", "Id", metaOrcamento.CategoriaAlvoId);
            return View(metaOrcamento);
        }

        // POST: MetaOrcamento/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("TetoMensal,CategoriaAlvoId,Id,Nome,ValorAlvo,Prazo,DataCriacao,UsuarioId")] MetaOrcamento metaOrcamento)
        {
            if (id != metaOrcamento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(metaOrcamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MetaOrcamentoExists(metaOrcamento.Id))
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
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", metaOrcamento.UsuarioId);
            ViewData["CategoriaAlvoId"] = new SelectList(_context.Categorias, "Id", "Id", metaOrcamento.CategoriaAlvoId);
            return View(metaOrcamento);
        }

        // GET: MetaOrcamento/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metaOrcamento = await _context.MetasOrcamento
                .Include(m => m.Usuario)
                .Include(m => m.CategoriaAlvo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (metaOrcamento == null)
            {
                return NotFound();
            }

            return View(metaOrcamento);
        }

        // POST: MetaOrcamento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var metaOrcamento = await _context.MetasOrcamento.FindAsync(id);
            if (metaOrcamento != null)
            {
                _context.MetasOrcamento.Remove(metaOrcamento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MetaOrcamentoExists(Guid id)
        {
            return _context.MetasOrcamento.Any(e => e.Id == id);
        }
    }
}
