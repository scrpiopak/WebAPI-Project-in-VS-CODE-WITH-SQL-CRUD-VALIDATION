## Enterprise APIs validate data before saving.

## (1) Add Validation in Model
Open User.cs from Models.
namespace EnterpriseERP.APISQL.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}

## Now update it to:

using System.ComponentModel.DataAnnotations;
namespace EnterpriseERP.APISQL.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}

## Understand each line deeply.
1. [Required]
This means: “This field cannot be empty or missing.” For: 
[Required]
public string Name { get; set; }

Following will become invalid:
{
  "email": "abc@gmail.com"
}
or
{
  "name": "",
  "email": "abc@gmail.com"
}

2. [EmailAddress]
This validates email format.
Allowed: abc@gmail.com
Rejected: hello or abc

## (2) Update Controller
Update POST method in Controllers/UserController.cs

[HttpPost]
public async Task<IActionResult> AddUser(User user)
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }
    await _context.Users.AddAsync(user);
    await _context.SaveChangesAsync();
    return Ok(user);
}

## ModelState
ASP.NET automatically checks validations:
[Required]
[EmailAddress]
and stores result inside: ModelState
This line: ModelState.IsValid asks: “Did validation pass?” 
If yes: true
If failed: false, return BadRequest(ModelState);
returns HTTP: 400 Bad Request, Meaning: “Client sent invalid data.”

## Test with swagger and input false cases to check the validation is working or not