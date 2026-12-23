using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CustomerController(ICustomerService customers) : Controller
{
    public async Task<IActionResult> Index() => View(await customers.GetListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadMembershipsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,Email,MembershipTypeId")] Customer customer)
    {
        if (!ModelState.IsValid)
        {
            await LoadMembershipsAsync();
            return View(customer);
        }

        await customers.CreateAsync(customer);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync() =>
        ViewBag.Memberships = new SelectList(
            await customers.GetMembershipTypesAsync(), "Id", "Name");
}
