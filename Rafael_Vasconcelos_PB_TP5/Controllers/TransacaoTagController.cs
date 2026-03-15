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
    public class TransacaoTagController : Controller
    {
        private readonly Contexto _context;

        public TransacaoTagController(Contexto context)
        {
            _context = context;
        }

        // GET: TransacaoTag
        public async Task<IActionResult> Index()
        {
            var contexto = _context.TransacoesTags.Include(t => t.Tag).Include(t => t.Transacao);
            return View(await contexto.ToListAsync());
        }

        // GET: TransacaoTag/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transacaoTag = await _context.TransacoesTags
                .Include(t => t.Tag)
                .Include(t => t.Transacao)
                .FirstOrDefaultAsync(m => m.TransacaoId == id);
            if (transacaoTag == null)
            {
                return NotFound();
            }

            return View(transacaoTag);
        }

        // GET: TransacaoTag/Create
        public IActionResult Create()
        {
            ViewData["TagId"] = new SelectList(_context.Tags, "Id", "Id");
            ViewData["TransacaoId"] = new SelectList(_context.Transacoes, "Id", "Id");
            return View();
        }

        // POST: TransacaoTag/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransacaoId,TagId")] TransacaoTag transacaoTag)
        {
            if (ModelState.IsValid)
            {
                transacaoTag.TransacaoId = Guid.NewGuid();
                _context.Add(transacaoTag);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TagId"] = new SelectList(_context.Tags, "Id", "Id", transacaoTag.TagId);
            ViewData["TransacaoId"] = new SelectList(_context.Transacoes, "Id", "Id", transacaoTag.TransacaoId);
            return View(transacaoTag);
        }

        // GET: TransacaoTag/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transacaoTag = await _context.TransacoesTags.FindAsync(id);
            if (transacaoTag == null)
            {
                return NotFound();
            }
            ViewData["TagId"] = new SelectList(_context.Tags, "Id", "Id", transacaoTag.TagId);
            ViewData["TransacaoId"] = new SelectList(_context.Transacoes, "Id", "Id", transacaoTag.TransacaoId);
            return View(transacaoTag);
        }

        // POST: TransacaoTag/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("TransacaoId,TagId")] TransacaoTag transacaoTag)
        {
            if (id != transacaoTag.TransacaoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transacaoTag);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransacaoTagExists(transacaoTag.TransacaoId))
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
            ViewData["TagId"] = new SelectList(_context.Tags, "Id", "Id", transacaoTag.TagId);
            ViewData["TransacaoId"] = new SelectList(_context.Transacoes, "Id", "Id", transacaoTag.TransacaoId);
            return View(transacaoTag);
        }

        // GET: TransacaoTag/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transacaoTag = await _context.TransacoesTags
                .Include(t => t.Tag)
                .Include(t => t.Transacao)
                .FirstOrDefaultAsync(m => m.TransacaoId == id);
            if (transacaoTag == null)
            {
                return NotFound();
            }

            return View(transacaoTag);
        }

        // POST: TransacaoTag/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var transacaoTag = await _context.TransacoesTags.FindAsync(id);
            if (transacaoTag != null)
            {
                _context.TransacoesTags.Remove(transacaoTag);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TransacaoTagExists(Guid id)
        {
            return _context.TransacoesTags.Any(e => e.TransacaoId == id);
        }
    }
}
