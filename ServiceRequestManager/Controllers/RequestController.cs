using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceRequestManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly IServiceRequestRepository _serviceRequest;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<User> _userRepository;

        public RequestController(IServiceRequestRepository serviceRequest,
                                  IRepository<Customer> customerRepository,
                                  IRepository<User> userRepository)
        {
            _serviceRequest = serviceRequest;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
        }

        // GET: api/<RequestController>
        [HttpGet]
        public async Task<IEnumerable<ServiceRequest>> Get()
        {
            return await _serviceRequest.GetAllAsync();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse>> Get(int id)
        {
            var result = new ApiResponse();
            try
            {
                var request = await _serviceRequest.GetByIdAsync(id);
                if (request == null)
                {
                    result.HasError = true;
                    result.ErrorCode = StatusCodes.Status404NotFound;
                    result.ErrorMessage = "Not found data";
                    return NotFound(result);
                }
                result.Result = request;
                return result;
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error creating service request");
                result.HasError = true;
                result.ErrorCode = StatusCodes.Status500InternalServerError;
                result.ErrorMessage = "An error occurred while processing your request";
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse>> Post([FromBody] RequestDto serviceRequest)
        {
            var result = new ApiResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    result.HasError = true;
                    result.ErrorCode = StatusCodes.Status400BadRequest;
                    result.ErrorMessage = "Invalid request data";
                    result.ValidationErrors = ModelState.ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                    return BadRequest(result);
                }
                //var customer = await _customerRepository.GetByIdAsync(serviceRequest.CustomerId);
                //if (customer == null)
                //{
                //    result.HasError = true;
                //    result.ErrorCode = StatusCodes.Status404NotFound;
                //    result.ErrorMessage = "Customer not found";
                //    return NotFound(result);
                //}

                //var user = await _userRepository.GetByIdAsync(serviceRequest.UserId);
                //if (user == null)
                //{
                //    result.HasError = true;
                //    result.ErrorCode = StatusCodes.Status404NotFound;
                //    result.ErrorMessage = "User not found";
                //    return NotFound(result);
                //}
                var request = new ServiceRequest
                {
                    CreatedAt = DateTime.UtcNow,
                    BusinessId = 1,
                    CustomerRequesterId = serviceRequest.customerRequesterId,
                    BusinessOwnerId = serviceRequest.businessOwnerId,
                    Title = serviceRequest.Title,
                    Description = serviceRequest.Description,
                };

                await _serviceRequest.AddAsync(request);
                await _serviceRequest.SaveChangesAsync();
                var res = await _serviceRequest.GetByIdAsync(request.Id);
                result.Result = res;
                return Ok(result);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error creating service request");
                result.HasError = true;
                result.ErrorCode = StatusCodes.Status500InternalServerError;
                result.ErrorMessage = "An error occurred while processing your request";
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }

        // PUT api/<RequestController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<RequestController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
