using Application.Features.Products.Commands.Create;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateProductCommand createProductCommand)
    {
        //CreatedBrandCommand gönderildi ve gelen response CreatedBrandResponse türünde oldu.
        CreatedProductResponse response = await Mediator.Send(createProductCommand);
        return Ok(response);
    }
}
