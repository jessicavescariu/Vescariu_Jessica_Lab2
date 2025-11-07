public IActionResult OnGet()
{
    var bookList = _context.Book
    .Include(b => b.Author)
    .Select(x => new
    {
        x.ID,
        BookFullName = x.Title + " - " + x.Author.LastName + " " +
   x.Author.FirstName
    });

    ViewData["BookID"] = new SelectList(bookList, "ID",
   "BookFullName");
    ViewData["MemberID"] = new SelectList(_context.Member, "ID",
   "FullName");
    return Page();
}