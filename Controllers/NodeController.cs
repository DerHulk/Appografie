using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Appografie.Data;
using Appografie.Models;

namespace Appografie.Controllers
{
    public class NodeController : Controller
    {
        private readonly AppografieContext _context;

        public NodeController(AppografieContext context)
        {
            _context = context;
        }

        // GET: NodeModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.NodeModel.ToListAsync());
        }

        // GET: NodeModels/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nodeModel = await _context.NodeModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nodeModel == null)
            {
                return NotFound();
            }

            return View(nodeModel);
        }

        // GET: NodeModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NodeModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Label,Type")] NodeModel nodeModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nodeModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nodeModel);
        }

        // GET: NodeModels/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nodeModel = await _context.NodeModel.FindAsync(id);
            if (nodeModel == null)
            {
                return NotFound();
            }
            return View(nodeModel);
        }

        // POST: NodeModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Label,Type")] NodeModel nodeModel)
        {
            if (id != nodeModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nodeModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NodeModelExists(nodeModel.Id))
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
            return View(nodeModel);
        }

        // GET: NodeModels/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nodeModel = await _context.NodeModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nodeModel == null)
            {
                return NotFound();
            }

            return View(nodeModel);
        }

        // POST: NodeModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var nodeModel = await _context.NodeModel.FindAsync(id);
            if (nodeModel != null)
            {
                _context.NodeModel.Remove(nodeModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NodeModelExists(string id)
        {
            return _context.NodeModel.Any(e => e.Id == id);
        }
    }
}
