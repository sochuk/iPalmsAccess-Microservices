using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Shared.Services;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Shared.Exceptions;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Utilities;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Shared.Base
{

    [ApiController]
    [Authorize]
    public abstract class BaseController<Entity, Context, Filter, Service> : ControllerBase
        where Entity : class
        where Context : DbContext
        where Filter : BaseFilter<Entity>
        where Service : BaseService<Entity, Context>
    {
        protected Context _context;
        protected string _wfDocTypeId;
        protected Service _service;
        protected AuditContext _auditContext;
        protected IMapper _mapper;
        protected string _permissionID = string.Empty;
        protected AuthorizationService _authorizationService;
        
        public BaseController(Context context, AuditContext auditContext, Service service, IMapper mapper, AuthorizationService authorizationService)
        {
            _mapper = mapper;
            _service = service;
            _auditContext = auditContext;
            _context = context;
            _authorizationService = authorizationService;
        }


        protected T CopyFromQueryString<T>(T obj) where T : class
        {

            if (obj == null)
                obj = (T)Activator.CreateInstance(typeof(T));

            var queryKeys = Request.Query.Select(d => d.Key.ToLower()).ToList();


            if (queryKeys != null && queryKeys.Count > 0)
            {
                PropertyInfo[] properties = obj.GetType().GetProperties();

                foreach (var property in properties)
                {
                    if (!queryKeys.Contains(property.Name.ToLower()))
                        continue;
                    var val = Request.Query[property.Name].ToString();
                    if (string.IsNullOrWhiteSpace(val))
                        continue;
                    try
                    {
                        obj.SetPropertyValue(property, val);
                    }
                    catch { }
                }
            }
            return obj;
        }

        protected T CopyFromForm<T>(T obj) where T : class
        {

            if (obj == null)
                obj = (T)Activator.CreateInstance(typeof(T));

            var queryKeys = Request.Form.Select(d => d.Key.ToLower()).ToList();


            if (queryKeys != null && queryKeys.Count > 0)
            {
                PropertyInfo[] properties = obj.GetType().GetProperties();

                foreach (var property in properties)
                {
                    if (!queryKeys.Contains(property.Name.ToLower()))
                        continue;
                    var val = Request.Form[property.Name].ToString();
                    if (string.IsNullOrWhiteSpace(val))
                        continue;
                    try
                    {
                        obj.SetPropertyValue(property, val);
                    }
                    catch { }
                }
            }
            return obj;
        }

        protected string GetAuthorizationToken()
        {
            var authHeader = string.Empty;
            if (Request.Headers.TryGetValue("Authorization", out var auth)) { 

                authHeader = auth.ToString();
                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("No authorization headers"); 
                }

                var parts = authHeader.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                // Format yang valid: "Bearer {token}"
                if (parts.Length != 2)
                {
                    throw new Exception("No authorization headers");
                }
                return parts[1];
            }
            else throw new Exception("No authorization headers");

        }
        protected DecodedToken DecodeToken()
        {

            string tokenString = GetAuthorizationToken();
            return JwtTokenRepository.DecodeToken(tokenString);
        }
        protected virtual ObjectList<Entity> GetList(Filter filter, bool checkPermission)
        {

            var token = DecodeToken();
            filter.Username = token.UserName;
            if (checkPermission)
                GetPermission(token.UserName);
            return _service.GetList(filter);
        }


        protected virtual ObjectList<Entity> GetListAll(GeneralPagingFilter filter, bool checkPermission)
        {
            var token = DecodeToken();
            filter.Username = token.UserName;
            if (checkPermission)
                GetPermission(token.UserName);
            return _service.GetListAll(filter);
        }


        protected virtual string GetExcel(Filter filter, string workSheetName, List<string> excludedFieldNames, bool checkPermission)
        {
            var data = GetList(filter, checkPermission).Data.ToList();
            if (string.IsNullOrWhiteSpace(workSheetName))
                workSheetName = "data";
            var excelStream = ExcelGenerator.GetExcelStream(data, workSheetName, excludedFieldNames);
            return Convert.ToBase64String(excelStream);

        }


        protected virtual string GetExcelAll(GeneralPagingFilter filter, string workSheetName, List<string> excludedFieldNames, bool checkPermission)
        {
            var data = GetListAll(filter, checkPermission).Data.ToList();
            if (string.IsNullOrWhiteSpace(workSheetName))
                workSheetName = "data";
            var excelStream = ExcelGenerator.GetExcelStream(data, workSheetName, excludedFieldNames);
            return Convert.ToBase64String(excelStream);
            //return File(
            //   excelStream,
            //   "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            //   workSheetName + ".xlsx");
        }




        [HttpGet]
        [Route("excel")]
        public virtual IActionResult Excel([FromQuery] Filter filter, [FromQuery] string WorkSheetName, [FromQuery] List<string> ExcludedFieldNames)
        {
            try
            {
                filter = CopyFromForm(filter);
                return Ok(GetExcel(filter, WorkSheetName, ExcludedFieldNames, true));
            }
            catch(Exception ex) {
                return StatusCode(500, ex);
            }
            
        }

        [HttpPost]
        [Route("excel")]
        public virtual IActionResult ExcelPost([FromQuery] string WorkSheetName, [FromQuery] List<string> ExcludedFieldNames, [FromBody] Filter filter = null )
        {
            if (filter == null) filter = CopyFromQueryString(filter);
            try
            {
                return Ok(GetExcel(filter, WorkSheetName, ExcludedFieldNames, true));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpGet]
        [Route("excelall")]
        public virtual IActionResult ExcelAll([FromQuery] GeneralPagingFilter filter, [FromQuery] string WorkSheetName, [FromQuery] List<string> ExcludedFieldNames)
        {
            try
            {
                filter = CopyFromForm(filter);
                return Ok(GetExcelAll(filter, WorkSheetName, ExcludedFieldNames, true));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
           
            
        }

        [HttpPost]
        [Route("excelall")]
        public virtual IActionResult ExcelAllPost([FromQuery] string WorkSheetName, [FromQuery] List<string> ExcludedFieldNames, [FromBody] GeneralPagingFilter filter = null)
        {
            try
            {
                filter = CopyFromQueryString(filter);
                return Ok(GetExcelAll(filter, WorkSheetName, ExcludedFieldNames, true));
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex);
            }
        }




        [HttpGet]
        [Route("listallcount")]
        public virtual IActionResult ListAllCount()
        {
            try
            {
                var token = DecodeToken();
                return Ok(_service.GetListCountAll(token.UserName));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpGet]
        [Route("listcount")]
        public virtual IActionResult ListCount([FromQuery] Filter filter)
        {

            try
            {
                var token = DecodeToken();
                filter.Username = token.UserName;
                return Ok(_service.GetList(filter).AllRecordCount);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }



        protected virtual Entity GetEntity(string Id)
        {
            var token = DecodeToken();
            GetPermission(token.UserName);
            return _service.GetEntityById(token.UserName, Id);
        }


        protected virtual bool DeleteEntity(Entity entity)
        {
            var token = DecodeToken();
            var permission = GetPermission(token.UserName);
            if (!permission.AllowDelete)
                throw new ExceptionNoActionAccess("Delete pada " + _permissionID);
            _service.Delete(entity, true, token.UserName);
            return true;
        }




        [HttpGet]
        [Route("delete/{Id}")]
        public virtual IActionResult Delete([FromRoute] string Id)
        {
            try
            {
                var token = DecodeToken();
                var permission = GetPermission(token.UserName);
                if (!permission.AllowDelete)
                    throw new ExceptionNoActionAccess("Delete pada " + _permissionID);
                _service.DeleteById(Id, true, token.UserName);
                return Ok(true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

       
        protected virtual bool ApproveEntity(Entity entity)
        {
            var token = DecodeToken();
            var permission = GetPermission(token.UserName);
            if (!permission.AllowApprove)
                throw new ExceptionNoActionAccess("Approve pada " + _permissionID);
            _service.Approve(entity, true, token.UserName);
            return true;
        }

        
        protected virtual bool CancelApproveEntity(Entity entity,string comment)
        {
            var token = DecodeToken();
            var permission = GetPermission(token.UserName);
            if (!permission.AllowCancel)
                throw new ExceptionNoActionAccess("Cancel approve pada " + _permissionID);
            _service.CancelApprove(entity,comment, true, token.UserName);
            return true;
        }


        protected virtual bool UpdateEntity(Entity entity)
        {
            var token = DecodeToken();
            var permission = GetPermission(token.UserName);
            if (!permission.AllowDelete)
                throw new ExceptionNoActionAccess("Edit pada " + _permissionID);
            _service.Update(entity, true, token.UserName);
            return true;
        }


        protected virtual string InsertEntity(Entity entity)
        {
            var token = DecodeToken();
            object[] keyValues;
            var permission = GetPermission(token.UserName);
            if (!permission.AllowAdd)
                throw new ExceptionNoActionAccess("Add pada " + _permissionID);
            _service.Insert(entity, true, token.UserName, out keyValues);
            return _service.EntityKeyToString(keyValues);

        }




        [HttpGet]
        [Route("getpermission")]
        public virtual IActionResult GetPermission()
        {
            try
            {
                var token = DecodeToken();
                return Ok(GetPermission(token.UserName));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        
        }

        protected USERACCESS GetPermission(string userName)
        {

            if (!string.IsNullOrWhiteSpace(_permissionID))
            {
                var permission = _authorizationService.GetAuthorizedMenu(userName,string.Empty, _permissionID, new List<string> { }).FirstOrDefault();
                if (permission == null)
                    throw new ExceptionNoMenuAccess(_permissionID);
            }
            return new USERACCESS { ACTIVE = true, AllowAdd = true, AllowApprove = true, AllowCancel = true, AllowDelete = true, AllowEdit = true, USERNAME = userName, MENUCODE = _permissionID };
        }



        [HttpGet]
        [Route("simplelist")]
        public IActionResult SimpleDataList([FromQuery] Filter filter)
        {
            try
            {
                var token = DecodeToken();
                filter.Username = token.UserName;
                return Ok(ConvertEntityToSelectOption(_service.GetList(filter).Data));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        

        protected virtual IEnumerable<SelectOptionItem> ConvertEntityToSelectOption(IEnumerable<Entity> entities)
        {
            throw new Exception("Please convert Entity to Select Option Manually");
        }

        
    }

   
    [ApiController]
    [Authorize]
    public abstract class EntityController<Entity, Context, Filter, Service> : BaseController<Entity,Context,Filter,Service>
        where Entity : class
        where Context : DbContext
        where Filter : BaseFilter<Entity>
        where Service : BaseService<Entity, Context>
    {
       
        public EntityController(Context context, AuditContext auditContext, Service service, IMapper mapper,AuthorizationService authorizationService) :base(context,auditContext,service,mapper,authorizationService)
        {
        }


        
        [HttpGet]
        [Route("list")]
        public virtual IActionResult List([FromQuery]Filter filter = null)
        {
            if (filter == null)
                filter = (Filter)Activator.CreateInstance(typeof(Filter));
            
            try
            {
                
                return Ok(GetList(filter, true));
            }
            catch(Exception ex) 
            { 
                return StatusCode(500, ex); 
            }

            
        }

        [HttpPost]
        [Route("list")]
        public virtual IActionResult ListPost([FromBody]Filter filter = null)
        {
            if (filter == null)
                filter = (Filter)Activator.CreateInstance(typeof(Filter));
            try
            {
               
                return Ok(GetList(filter, true));
            }
            catch(Exception ex) 
            {
                return StatusCode(500, ex);
            }
            
        }


        [HttpGet]
        [Route("datalist")]
        public virtual IActionResult DataList([FromQuery] Filter filter=null)
        {
            try
            {
                var token = DecodeToken();
                filter.Username = token.UserName;
                return Ok(_service.GetList(filter).Data);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpPost]
        [Route("datalist")]
        public virtual IActionResult DataListPost([FromBody] Filter filter=null)
        {
            try
            {
                var token = DecodeToken();
                filter = CopyFromQueryString(filter);
                filter.Username = token.UserName;
                return Ok(_service.GetList(filter).Data);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpGet]
        [Route("listall")]
        public virtual IActionResult ListAll([FromQuery]GeneralPagingFilter filter)
        {
            
            try
            {
                return Ok(GetListAll(filter, true));
            }
            catch(Exception ex) 
            {
                return StatusCode(500, ex);
            }
            



        }

        [HttpPost]
        [Route("listall")]
        public virtual IActionResult ListAllPost([FromBody] GeneralPagingFilter filter)
        {
            try
            {
                filter = CopyFromQueryString(filter);
                return Ok(GetListAll(filter, true));
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex);
            }
        }



        


        [HttpGet]
        [Route("get")]
        public virtual IActionResult Get([FromQuery] Filter filter)
        {
            try
            {
                var token = DecodeToken();
                filter.Username = token.UserName;
                GetPermission(token.UserName);
                return Ok(_service.GetEntity(filter.Username, filter.BuildEntityPredicate()));
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex);
            }

        }

        [HttpGet]
        [Route("get/{Id}")]
        public virtual IActionResult Get([FromRoute] string Id,[FromQuery]string mode="View")
        {
            try
            {
                EntityWithAction<Entity> entityWithAction = new EntityWithAction<Entity>();
                var entity = GetEntity(Id);
                entityWithAction.Data = entity;
                entityWithAction.IsValidAction = _service.IsValidAction(mode, entity);
                return Ok(entityWithAction);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }






        [HttpPost]
        [Route("delete")]
        public virtual IActionResult Delete([FromBody]Entity entity)
        {
            try
            {
                return Ok(DeleteEntity(entity));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        

        [HttpPost]
        [Route("edit")]
        public virtual IActionResult Update([FromBody]Entity entity)
        {
            try
            {
                return Ok(UpdateEntity(entity));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }




       

        [HttpPost]
        [Route("new")]
        public virtual IActionResult Insert([FromBody]Entity entity)
        {
            try
            {
                return Ok(InsertEntity(entity));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }

        }


        [HttpGet]
        [Route("initnew")]
        public virtual IActionResult InitNew()
        {
            try
            {
                var token = DecodeToken();
                var permission = GetPermission(token.UserName);
                return Ok(_service.InitNew(token.UserName));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpPost]
        [Route("approve")]
        public virtual IActionResult Approve([FromBody] Entity entity)
        {
            try
            {
                return Ok(ApproveEntity(entity));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }

        }
        [HttpPost]
        [Route("cancelapprove")]
        public virtual IActionResult CancelApprove([FromBody] Entity entity,[FromQuery]string comment="")
        {
            try
            {
                return Ok(CancelApproveEntity(entity, comment));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }

        }

        [HttpPost]
        [Route("upload")]
        public virtual IActionResult Upload([FromBody] BaseUploadParam<Entity> param)
        {
            try
            {
                var token = DecodeToken();
                return Ok(_service.Upload(param.Data, token.UserName, param.DeviceId));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

    }

    //[ApiController]
    //[Authorize]
    //public class EntityControllerWF<Entity, Context, Filter, Service>:EntityController<Entity,Context,Filter,Service>
    //    where Entity : class
    //    where Context : DbContext
    //    where Filter : BaseFilter<Entity>
    //    where Service : BaseServiceWF<Entity, Context>
    //{

    //    public EntityControllerWF(Context context, AuditContext auditContext, Service service, IMapper mapper, AuthorizationService authorizationService)
    //    :base(context,auditContext,service,mapper,authorizationService)
    //    {

    //    }

    //    #region Workflow Functions
    //    [HttpGet]
    //    [Route("getforapproval/{Id}")]
    //    public virtual EntityWithAction<Entity> Get([FromRoute] long Id)
    //    {
    //        EntityWithAction<Entity> entityWithAction = new EntityWithAction<Entity>();
    //        var entity = _service.GetEntityByWFTransNo(Id);
    //        entityWithAction.Data = entity;
    //        entityWithAction.IsValidAction = _service.IsValidAction(EntityAction.View, entity);
    //        return entityWithAction;
    //    }

    //    [HttpPost]
    //    [Route("sendapproval")]
    //    public virtual void SendApproval([FromBody] Entity entity, [FromQuery] ApprovalData approvalData)
    //    {
    //        var token = DecodeToken();
    //        _service.WFSendApproval(entity, approvalData,false, token.UserName);
    //    }


    //    [HttpPost]
    //    [Route("askapproval")]
    //    public virtual void AskApproval([FromBody] Entity entity, [FromQuery] ApprovalData approvalData, [FromServices] WorkflowService workflowService)
    //    {
    //        var token = DecodeToken();
    //        approvalData.ActionCode = "SUBM";
    //        _service.WFSendApproval(entity, approvalData,true, token.UserName);
    //    }
    //    #endregion
    //}

    [ApiController]
    [Authorize]
    public abstract class ViewModelController<Entity, ViewModel, EntityMapper, Context, Filter, Service> : BaseController<Entity, Context, Filter, Service>
        where Entity : class
        where ViewModel : class
        where Context : DbContext
        where Filter : BaseFilter<Entity>
        where Service : BaseService<Entity, Context>
        where EntityMapper : BaseMapper<Entity, ViewModel>
    {
        protected EntityMapper _entityMapper;
        public ViewModelController(Context context, AuditContext auditContext, Service service, IMapper mapper, AuthorizationService authorizationService) :
            base(context, auditContext, service, mapper, authorizationService)
        {
            SetEntityMapper();
        }

        protected virtual void SetEntityMapper()
        {
            throw new Exception("Please initialize the entity mapper");
        }

        [HttpGet]
        [Route("list")]
        public virtual IActionResult ListVM([FromQuery] Filter filter)
        {
            
            try
            {
                return Ok(GetList(filter, false).ConvertTo<ViewModel, Context>(_entityMapper));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
           
        }

        [HttpPost]
        [Route("list")]
        public virtual IActionResult ListPostVM([FromBody] Filter filter)
        {
           
            try
            {
                return Ok( GetList(filter, false).ConvertTo<ViewModel, Context>(_entityMapper));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
            
        }


        [HttpGet]
        [Route("datalist")]
        public virtual IActionResult DataListVM([FromQuery] Filter filter)
        {
            try
            {
                var token = DecodeToken();
                filter.Username = token.UserName;
                return Ok(_service.GetList(filter).ConvertTo<ViewModel, Context>(_entityMapper).Data);
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }

        [HttpPost]
        [Route("datalist")]
        public virtual IActionResult DataListPostVM([FromBody] Filter filter)
        {
            try
            {
                var token = DecodeToken();
                filter = CopyFromQueryString(filter);
                filter.Username = token.UserName;
                return Ok(_service.GetList(filter).ConvertTo<ViewModel, Context>(_entityMapper).Data);
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }




        [HttpGet]
        [Route("listall")]
        public virtual IActionResult ListVM([FromQuery] GeneralPagingFilter filter)
        {
            try
            {
                return Ok(GetListAll(filter, false).ConvertTo<ViewModel, Context>(_entityMapper));
            }
            catch (Exception ex) { return StatusCode(500, ex); }



        }

        [HttpPost]
        [Route("listall")]
        public virtual IActionResult ListAllPostVM([FromBody] GeneralPagingFilter filter)
        {
            try
            {
               
                return Ok(GetListAll(filter, false).ConvertTo<ViewModel, Context>(_entityMapper));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }




        [HttpGet]
        [Route("get/{Id}")]
        public virtual IActionResult GetVM([FromRoute] string Id, [FromQuery] string mode= "View")
        {
            try
            {
                EntityWithAction<ViewModel> entityWithAction = new EntityWithAction<ViewModel>();
                Entity entity = GetEntity(Id);

                entityWithAction.Data = _entityMapper.ToViewModel(entity);
                entityWithAction.IsValidAction = _service.IsValidAction(mode, entity);
                return Ok(entityWithAction);
            }
            catch (Exception ex) { return StatusCode(500, ex); }

        }

        [HttpPost]
        [Route("delete")]
        public virtual IActionResult DeleteVM([FromBody] ViewModel viewModel)
        { 
            try
            {
                return Ok(DeleteEntity(_entityMapper.ToEntity(viewModel)));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }


        [HttpPost]
        [Route("edit")]
        public virtual IActionResult UpdateVM([FromBody] ViewModel viewModel)
        {
            try
            {
                return Ok(UpdateEntity(_entityMapper.ToEntity(viewModel)));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }

        [HttpPost]
        [Route("new")]
        public virtual IActionResult InsertVM([FromBody] ViewModel viewModel)
        {
            try
            {
                return Ok(InsertEntity(_entityMapper.ToEntity(viewModel)));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }


        [HttpGet]
        [Route("initnew")]
        public virtual IActionResult InitNewVM()
        {
            try
            {
                var token = DecodeToken();
                return Ok(_entityMapper.ToViewModel(_service.InitNew(token.UserName)));
            }
            catch (Exception ex) { return StatusCode(500, ex); }
        }

        [HttpPost]
        [Route("approve")]
        public virtual IActionResult ApproveVM([FromBody] ViewModel viewModel)
        {
            try
            {
                return Ok(ApproveEntity(_entityMapper.ToEntity(viewModel)));
            }
            catch (Exception ex) { return StatusCode(500, ex); }

        }
        [HttpPost]
        [Route("cancelapprove")]
        public virtual IActionResult CancelApproveVM([FromBody] ViewModel viewModel, [FromQuery] string comment)
        {
            try
            {
                return Ok(CancelApproveEntity(_entityMapper.ToEntity(viewModel), comment));
            }
            catch (Exception ex) { return StatusCode(500, ex); }

        }

        [HttpPost]
        [Route("upload")]
        public virtual IActionResult Upload([FromBody] BaseUploadParam<ViewModel> param)
        {
            try
            {
                var token = DecodeToken();
                var data = new List<Entity>();
                foreach (var item in param.Data)
                {
                    data.Add(_entityMapper.ToEntity(item));
                }
                return Ok(_service.Upload(data, token.UserName, param.DeviceId));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }



    }


    //[ApiController]
    //[Authorize]
    //public class ViewModelControllerWF<Entity, ViewModel, EntityMapper, Context, Filter, Service>:
    //    ViewModelController<Entity, ViewModel, EntityMapper, Context, Filter, Service>

    //    where Entity : class
    //    where ViewModel : class
    //    where Context : DbContext
    //    where Filter : BaseFilter<Entity>
    //    where Service : BaseServiceWF<Entity, Context>
    //    where EntityMapper : BaseMapper<Entity, ViewModel>
    //{
    //    public ViewModelControllerWF(Context context, AuditContext auditContext, Service service, IMapper mapper, AuthorizationService authorizationService) :
    //        base(context, auditContext, service, mapper, authorizationService)
    //    {

    //    }
    //    #region Workflow Functions
    //    [HttpGet]
    //    [Route("getforapproval/{Id}")]
    //    public virtual EntityWithAction<ViewModel> Get([FromRoute] long Id)
    //    {
    //        EntityWithAction<ViewModel> entityWithAction = new EntityWithAction<ViewModel>();
    //        var entity = _service.GetEntityByWFTransNo(Id);
    //        entityWithAction.Data = _entityMapper.ToViewModel( entity);
    //        entityWithAction.IsValidAction = _service.IsValidAction(EntityAction.View, entity);
    //        return entityWithAction;
    //    }
    //    [HttpPost]
    //    [Route("sendapproval")]
    //    public virtual bool SendApproval([FromBody] ViewModel viewModel, [FromQuery] ApprovalData approvalData)
    //    {
    //        var token = DecodeToken();
    //        _service.WFSendApproval(_entityMapper.ToEntity(viewModel), approvalData,false, token.UserName);
    //        return true;
    //    }


    //    [HttpPost]
    //    [Route("askapproval")]
    //    public virtual bool AskApproval([FromBody] ViewModel viewModel, [FromQuery] ApprovalData approvalData, [FromServices] WorkflowService workflowService)
    //    {
    //        var token = DecodeToken();
    //        approvalData.ActionCode = "SUBM";
    //        _service.WFSendApproval(_entityMapper.ToEntity(viewModel), approvalData,true, token.UserName);
    //        return true;
    //    }
    //    #endregion

    //}


    public class EntityWithAction<Entity>
        where Entity:class
    {
        public Entity Data { get; set; }
        public bool IsValidAction { get; set; }
        
    }



}
