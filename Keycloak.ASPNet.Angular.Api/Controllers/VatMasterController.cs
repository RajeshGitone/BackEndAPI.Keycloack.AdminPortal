using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VatMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public VatMasterController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        // Get all VatMaster
        [HttpGet("SelectAllVatMaster")]
        public ActionResult<IEnumerable<VatMaster>> GetAll()
        {
            var vatmas = _dbContext.VatMaster.ToList();
            return Ok(vatmas);
        }

        // Create a new VatMaster
        [HttpPost("CreateVatMaster")]
        public ActionResult<VatMaster> Create([FromBody] VatMaster vatmas)
        {
            if (vatmas == null)
            {
                return BadRequest("VatMaster object is null.");
            }

            _dbContext.VatMaster.Add(vatmas);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = vatmas.VatID }, vatmas);
        }

        // Get a VatMaster by ID
        [HttpGet("SelectVatMaster{id}")]
        public ActionResult<VatMaster> GetById(long id)
        {
            var vatmas = _dbContext.VatMaster.Find(id);

            if (vatmas == null)
            {
                return NotFound();
            }

            return Ok(vatmas);
        }

        // Update an existing VatMaster
        [HttpPut("UpdateVatMaster{id}")]
        public ActionResult Update(long id, [FromBody] VatMaster vatmas)
        {
            if (id != vatmas.VatID)
            {
                return BadRequest("Vat master ID mismatch.");
            }

            var existingvatmas = _dbContext.VatMaster.Find(id);

            if (existingvatmas == null)
            {
                return NotFound();
            }

            existingvatmas.Country = vatmas.Country;
            existingvatmas.VatPercentage = vatmas.VatPercentage;
            existingvatmas.CreatedBy = vatmas.CreatedBy;
            existingvatmas.CreatedOn = vatmas.CreatedOn;
            existingvatmas.ModifiedBy = vatmas.ModifiedBy;
            existingvatmas.ModifiedOn = vatmas.ModifiedOn;


            // Update other properties as needed

            _dbContext.VatMaster.Update(existingvatmas);
            _dbContext.SaveChanges();

            return NoContent();
        }

        // Delete a VatMaster by ID
        [HttpDelete("DeleteVatMaster{id}")]
        public ActionResult Delete(long id)
        {
            var vatmas = _dbContext.VatMaster.Find(id);

            if (vatmas == null)
            {
                return NotFound();
            }

            _dbContext.VatMaster.Remove(vatmas);
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}
