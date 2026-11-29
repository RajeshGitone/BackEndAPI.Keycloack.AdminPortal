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
    public class CashDenominationsController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;

        public CashDenominationsController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        // Get all CashDenominations
        [HttpGet("SelectAllCashDenomination")]
        public ActionResult<IEnumerable<CashDenominations>> GetAll()
        {
            var cashdenomin = _dbContext.CashDenominations.ToList();
            return Ok(cashdenomin);
        }

        // Create a new CashDenominations
        [HttpPost("CreateCashDenomination")]
        public ActionResult<CashDenominations> Create([FromBody] CashDenominations cashdenomin)
        {
            if (cashdenomin == null)
            {
                return BadRequest("CashDenominations object is null.");
            }

            _dbContext.CashDenominations.Add(cashdenomin);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = cashdenomin.Id }, cashdenomin);
        }

        // Get a CashDenominations by ID
        [HttpGet("SelectCashDenomination{id}")]
        public ActionResult<CashDenominations> GetById(int id)
        {
            var cashdenomin = _dbContext.CashDenominations.Find(id);

            if (cashdenomin == null)
            {
                return NotFound();
            }

            return Ok(cashdenomin);
        }

        // Update an existing CashDenominations
        [HttpPut("UpdateCashDenomination{id}")]
        public ActionResult Update(int id, [FromBody] CashDenominations cashdenomin)
        {
            if (id != cashdenomin.Id)
            {
                return BadRequest("Cash denomination ID mismatch.");
            }

            var existingcashdenomin = _dbContext.CashDenominations.Find(id);

            if (existingcashdenomin == null)
            {
                return NotFound();
            }

            existingcashdenomin.SARDenomination = cashdenomin.SARDenomination;
            existingcashdenomin.IsActive = cashdenomin.IsActive;
            existingcashdenomin.CreatedBy = cashdenomin.CreatedBy;
            existingcashdenomin.CreatedDate = cashdenomin.CreatedDate;
            existingcashdenomin.ModifiedBy = cashdenomin.ModifiedBy;
            existingcashdenomin.ModifiedDate = cashdenomin.ModifiedDate;


            // Update other properties as needed

            _dbContext.CashDenominations.Update(existingcashdenomin);
            _dbContext.SaveChanges();

            return NoContent();
        }

        // Delete a CashDenominations by ID
        [HttpDelete("DeleteCashDenomination{id}")]
        public ActionResult Delete(int id)
        {
            var cashdenomin = _dbContext.CashDenominations.Find(id);

            if (cashdenomin == null)
            {
                return NotFound();
            }

            _dbContext.CashDenominations.Remove(cashdenomin);
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}