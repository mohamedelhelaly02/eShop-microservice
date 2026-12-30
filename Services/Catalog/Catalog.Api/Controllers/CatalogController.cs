using Catalog.Application.Commands;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Specs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Catalog.Api.Controllers;

[Authorize]
public class CatalogController(ISender sender) : BaseApiController
{
    [HttpGet]
    [Route("[action]/{id}", Name = "GetProductById")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(string id)
    {
        var product = await sender.Send(new GetProductByIdQuery(id));
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet]
    [Route("[action]", Name = "GetAllProducts")]
    [ProducesResponseType(typeof(IList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProducts([FromQuery] CatalogQueryFilter filter)
    {
        PagedResponse<ProductDto> pagedResponse = await sender.Send(new GetAllProductsQuery(filter));
        HttpContext.Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(pagedResponse.Meta));
        return Ok(pagedResponse);
    }

    [HttpGet]
    [Route("[action]/{name}", Name = "GetProductsByName")]
    [ProducesResponseType(typeof(IList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsByName(string name) => Ok(await sender.Send(new GetProductsByNameQuery(name)));

    [HttpGet]
    [Route("[action]/{brand}", Name = "GetProductsByBrand")]
    [ProducesResponseType(typeof(IList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsByBrand(string brand) => Ok(await sender.Send(new GetProductsByBrandQuery(brand)));

    [HttpGet]
    [Route("[action]", Name = "GetAllBrands")]
    [ProducesResponseType(typeof(IList<BrandDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllBrands() => Ok(await sender.Send(new GetAllBrandsQuery()));

    [HttpGet]
    [Route("[action]", Name = "GetAllTypes")]
    [ProducesResponseType(typeof(IList<TypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTypes() => Ok(await sender.Send(new GetAllTypesQuery()));

    [HttpPost]
    [Route("[action]", Name = "CreateProduct")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateProduct(CreateProductCommand request) => Ok(await sender.Send(request));

    [HttpPut]
    [Route("[action]", Name = "UpdateProduct")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProduct(UpdateProductCommand request) => Ok(await sender.Send(request));

    [HttpDelete]
    [Route("[action]/{id}", Name = "DeleteProduct")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteProduct(string id) => Ok(await sender.Send(new DeleteProductCommand(id)));
}
