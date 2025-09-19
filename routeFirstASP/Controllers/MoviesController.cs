using Microsoft.AspNetCore.Mvc;
using routeFirstASP.Models;

namespace routeFirstASP.Controllers
{
    public class MoviesController : Controller //mvc controller
    {
        //action
        //baseUrl/Movies/GetMovie/10?name=film
        //send name as a query string (?name=film)

        //default method = [HttpGet]
        //public void GetMovie(int? id, string name) //2 digts
        //{
        //}

        //Master Action
        //baseUrl/Movies/Index
        public string Index()
        {
            return $"hello from index";
        }

        [NonAction] //not accesible from the url
        public void DeleteMovie(int id)//Regular Method
        {
        }

        //public ContentResult GetMovie(int? id, string name)
        //{
        //    ContentResult result = new ContentResult();
        //    result.ContentType = "text/html"; // default is text, with html you can use tags like </br>
        //    result.StatusCode = 700;
        //    result.Content = $"movie with id = {id} </br>, name: {name}";
        //    return result;
        //}
        public IActionResult GetMovie(int? id, string name)
        {
            //BadRequest result inherit actionResult, ActionResult implement IActionResult
            if (id == null || id == 0)
                return BadRequest();
            else if (id < 10)
                return NotFound();
            else
                return Content(content: $"movie with id = {id} </br>, name: {name}", contentType: "text/html");
        }
        public IActionResult TestRedirect()
        {
            //return Redirect("https://translate.google.com/?sl=ar&tl=en&op=translate");
            //return Redirect("https://localhost:7217/Movies/GetMovie?id=10&name=film");
            //return RedirectToAction(actionName: "GetMovie", controllerName: "Movies", routeValues: new { id = 10 });
            //return RedirectToAction(actionName: nameof(GetMovie), controllerName: "Movies", routeValues: new { id = 10 });
            return RedirectToRoute(routeName: "default", routeValues: new { Action = nameof(GetMovie), Controller = "Movies", id = 10 });
        }
        //[HttpPost]
        //public IActionResult TestModelBinding([FromHeader] int? id, [FromHeader] string name)
        //{
        //    return Content(content: "");
        //}
        //[HttpPost]
        //public IActionResult TestModelBinding(/*[FromBody]*//*[FromForm] */ Movie movie)
        //{
        //    //body => row
        //    //{
        //    //    "id": 300,
        //    //    "name": "abc"
        //    //}

        //    //movie->Id,name
        //    //enter id and name for complex attripute movie
        //    return Content(content: "");
        //}
        //[HttpPost]
        //public IActionResult TestModelBinding()
        //{
        //    return Content(content: "");
        //}
        //[HttpPost]
        //public IActionResult TestModelBinding(int? id, string name, Movie movie)
        //{
        //    //movie->Id,name
        //    //https://localhost:7217/Movies/TestModelBinding?id=10&name=dalia
        //    //enter id and name for simple attripute (id and name) and complex (movie)

        //    //https://localhost:7217/Movies/TestModelBinding?id=10&name=dalia&movie.id=200&movie.name=film
        //    return Content(content: "");
        //}
        [HttpGet]
        public IActionResult TestModelBinding(int[] arr, int id, string name, Movie movie )
        {
            return Content(content: "");
        }
    }
}

/*
 * ACTIONS:
 * 1-must be public to be reached by routing
 * 2-can't be static (should be object)
 * 3-can't be extention method
 * 4-can't be a constructor, getter or setter
 * 5-can't have generics type
 * 6-you can't make an action with name of a method of the controller base class
 * 7-controller can't contain ref or out parameters
 * 
 * some of return types of action:-
 * 1-view
 * 2-empty result -> empty page
 * 3-redirected result -> redirct to new url
 * 4-json result
 * 5-javaScript result
 * 6-content result -> text
 * 7-file content result -> downloadable file (with binary content)
 * 8-file bath result -> downloadable file (with a path)
 * 9-file stream result -> downloadable file (with a file stream)
 * 
 * 
 * 
 * other types:- action take return type and convert it to string
 * return type->content result-> render browser html page
 * -----------------------------------------------------------------------------------------------------
 * Model Binding
 * 
 *   Attribute	    Simple	   Complex	        أشهر استخدام   
    [FromQuery]	      ✅	    ⚠️           	Query string
    [FromRoute]	      ✅	    ❌	            URL params
    [FromForm]	      ✅	    ✅	            POST form-data / x-www-form-urlencoded
    [FromBody]	      ❌     	✅	            JSON / raw body
    [FromHeader]	  ✅	    ⚠️             	Custom headers
 * 
 */