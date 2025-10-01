using AutoMapper;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Shared.EFCoreUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Shared.Services;
using iPalmsAccess.Shared.Utilities;
using iPalmsAccess.Shared;
using iPalmsAccess.Shared.Exceptions;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Shared.Base
{
    public class BaseService<Entity, Ctx>
        where Entity : class
        where Ctx : DbContext
    {
        protected Ctx _context;
        protected IMapper _mapper;
        protected AuditContext _auditContext;
        protected string _auditLogKey = "";
        protected string _keySeparator = "";
        protected AuthorizationService _authorizationService;
        protected bool _useHOAuthentication = false;
        protected bool _useHOAuthorization = false;
        protected bool _needAuthorizationOnView = false;

        protected bool _showApprovalHistory = false;

        protected bool _convertDeleteToUpdate = false;
        protected string _deletedStatus = "D";
        protected string _approvedStatus = "A";
        protected string _canceledStatus = "C";
        protected string _defaultStatus = "P";
        protected string _statusField = "STATUS";
     
        protected string _createdDateField = "CREATED";
        protected string _updatedDateField = "UPDATED";
        protected string _createdByField = "CREATEDBY";
        protected string _updatedByField = "UPDATEDBY";
        protected string _authorizationKey = string.Empty;
        protected bool _sendNotification = false;
        protected bool _customNotification = false;





        protected Dictionary<EntityAction, List<String>> _allowedStatusForAction;

        public BaseService(Ctx ctx, AuditContext auditContext, AuthorizationService authorizationService, IMapper mapper)
        {
            InitService(ctx, auditContext, mapper,  authorizationService);
        }

        

        private void InitService(Ctx ctx, AuditContext auditContext, IMapper mapper,AuthorizationService authorizationService)
        {
            _convertDeleteToUpdate = false;
            _showApprovalHistory = false;
            _showApprovalHistory = false;
            _context = ctx;
            _auditContext = auditContext;
            _mapper = mapper;
            _allowedStatusForAction = new Dictionary<EntityAction, List<string>>();
            
            _authorizationService = authorizationService;
        }




        
        protected virtual Expression<Func<Entity, bool>> BuildPermissionPredicate(string userName)
        {
            //Do nothing ==> code in the inherited class
            //For example : predicate = predicate.And(d=>d.UserName==userName)
            return PredicateBuilder.True<Entity>();
        }

        protected virtual void CheckEntityPermission(Entity entity, EntityAction action, string userName)
        {
            //code in the inherited class, if not authorized throw exception
            //For example : predicate = predicate.And(d=>d.UserName==userName)            
        }

        public virtual object[] StringToEntityKey(string Id)
        {
            if (Id.IndexOf(_keySeparator) >= 0)
            {
                string[] keyValues = Id.Split(new string[] { _keySeparator }, StringSplitOptions.RemoveEmptyEntries);
                return keyValues;
            }
            return new string[] { Id };
        }

        public virtual string EntityKeyToString(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length <= 0)
                return string.Empty;
            string Id = string.Empty;
            foreach (object o in keyValues)
            {
                Id += $"{o}{_keySeparator}";
            }
            return Id.Substring(0, Id.Length - _keySeparator.Length);

        }

        protected virtual void InsertToDb(Entity entity, string userName)
        {

            if (entity == null)
                ThrowException("Object null tidak bisa disave ke database");
            _context.Set<Entity>().Add(entity);
            
        }




       

        protected virtual void UpdateToDb(Entity entity, string userName)
        {
            if (entity == null)
                ThrowException("Object null tidak bisa disave ke database");
            _context.Update<Entity>(entity);
       
        }

        


        protected virtual void BeforeInsertOrUpdate(Entity entity, Entity existingEntity, bool insertMode, string userName)
        {
            
        }
        
        protected virtual void AfterCommitInsertOrUpdate(Entity entity, Entity existingEntity, bool insertMode, string userName)
        {

        }



        protected virtual void CheckStatusBeforeAction(EntityAction entityAction, Entity entity,string userName)
        {
            if (_allowedStatusForAction == null)
                return;
            if (_allowedStatusForAction.Count <= 0)
                return;
            try
            {
                var checkStatus = _allowedStatusForAction[entityAction];
                if (!checkStatus.Any())
                    return;
            }
            catch { }
            if (string.IsNullOrWhiteSpace(_statusField))
                return;
            var statusField = entity.GetProperty(_statusField);
            if (statusField == null)
                return;

            var currentStatus = statusField.GetValue(entity).ToString();
            if (_allowedStatusForAction[entityAction].Contains(currentStatus))
                return;
            switch(currentStatus)
            {
                case "A":
                    ThrowException("Data sudah diapprove");
                    return;
                case "P":
                    ThrowException("Data sudah diprocess");
                    return;
                case "C":
                    ThrowException("Data sudah dicancel");
                    return;
                case "D":
                    ThrowException("Data sudah dihapus");
                    return;
            }
            ThrowException("Gagal update");
        }



        protected virtual IQueryable<Entity> GetEntities(Expression<Func<Entity, bool>> predicate,BaseFilter<Entity> filter)
        {
            return _context.Set<Entity>().Where(predicate);
        }

        public ObjectList<Entity> GetList(Expression<Func<Entity, bool>> predicate, BaseFilter<Entity> filter)

        {
            GeneralPagingFilter pagingFilter = filter.GetPagingFilter();
            predicate = predicate.And(BuildPermissionPredicate(pagingFilter.Username));
            ObjectList<Entity> result = new ObjectList<Entity>();
            result.ConvertFromList(GetEntities(predicate,filter), pagingFilter.PageNo, pagingFilter.PageSize);
            return result;
        }

        public ObjectList<Entity> GetListAll(GeneralPagingFilter pagingFilter)
        {
            var predicate = PredicateBuilder.True<Entity>();
            predicate = predicate.And(BuildPermissionPredicate(pagingFilter.Username));
            ObjectList<Entity> result = new ObjectList<Entity>();
            result.ConvertFromList(GetEntities(predicate, null), pagingFilter.PageNo, pagingFilter.PageSize);
            return result;

        }

        

        public virtual Expression<Func<Entity, bool>> BuildEntityPredicate<Filter>(Filter filter)
            where Filter : BaseFilter<Entity>
        {

            var predicate = filter.BuildEntityPredicate();
            return predicate;
        }

        public ObjectList<Entity> GetList<Filter>(Filter filter)
            where Filter : BaseFilter<Entity>
        {
            return GetList(BuildEntityPredicate(filter),filter);
        }

        public int GetRecordCount<Filter>(Filter filter)
            where Filter : BaseFilter<Entity>
        {
            return GetList(filter).AllRecordCount;
        }

        public int GetListCountAll(string userName)
        {
            return GetListAll(new GeneralPagingFilter { Username = userName }).AllRecordCount;
        }

        public Entity GetEntity(string userName, Expression<Func<Entity, bool>> predicate)
        {
            var entity = _context.Set<Entity>().AsNoTracking().FirstOrDefault(predicate);
            if (entity == null)
                ThrowException("Record tidak ditemukan");
            CheckEntityPermission(entity, EntityAction.View, userName);
            return entity;
        }

        public virtual Entity GetEntityById(string userName, string Id)
        {
            object[] keyValues = StringToEntityKey(Id);
            return GetEntityByKey(userName, keyValues);
        }

        private Entity BaseGetEntityByKey(params object[] keyValues)
        {
            var entity = _context.Set<Entity>().Find(keyValues);
            if (entity != null)
                _context.Entry<Entity>(entity).State = EntityState.Detached;
            return entity;
        }
        public virtual Entity GetEntityByKey(string userName, params object[] keyValues)
        {
            var entity = BaseGetEntityByKey(keyValues);
            if (entity == null)
                ThrowException("Record tidak ditemukan");
            if (_needAuthorizationOnView)
                CheckEntityPermission(entity, EntityAction.View, userName);
            return entity;
        }

        protected void SetLastUpdate(Entity entity, string userName, bool insertMode)
        {
            DateTime now = DateTime.Now;
            var lastUpdateUser = entity.GetProperty(_updatedByField);
            if (lastUpdateUser != null)
                lastUpdateUser.SetValue(entity, userName);

            var lastUpdateDate = entity.GetProperty(_updatedDateField);
            if (lastUpdateDate != null)
                lastUpdateDate.SetValue(entity, DateTime.Now);

            if (insertMode)
            {
                var createdBy = entity.GetProperty(_createdByField);
                if (createdBy != null)
                    createdBy.SetValue(entity, userName);

                var createdDate = entity.GetProperty(_createdDateField);
                if (createdDate != null)
                    createdDate.SetValue(entity, now);
            }    
        }

        

        protected void SetLastStatus(Entity entity, string status)
        {
            
            if (!string.IsNullOrWhiteSpace(_statusField))
            {
                var statusProperty = entity.GetProperty(_statusField);
                if (statusProperty != null)
                {

                    statusProperty.SetValue(entity, status);
                }
            }
        }

        protected object[] GetPrimaryKeyValues(Entity entity)
        {
            return _context.FindPrimaryKeyValues(entity).ToArray();
        }


        public Entity Insert(Entity entity, bool commitToDb, string userName, out object[] keyValues)
        {
           
            keyValues = null;
            CheckStatusBeforeAction(EntityAction.Add, entity, userName);
            CheckEntityPermission(entity, EntityAction.Add, userName);
            if (!string.IsNullOrWhiteSpace(_defaultStatus))
                SetLastStatus(entity, _defaultStatus);
            BeforeInsertOrUpdate(entity, null, true, userName);
            SetLastUpdate(entity, userName, true);
            InsertToDb(entity, userName);
            
            if (commitToDb)
            {
                try
                {
                   _context.SaveChanges();
                    AfterCommitInsertOrUpdate(entity, null, true, userName);
                    keyValues = GetPrimaryKeyValues(entity);
                    _auditContext.SaveAuditTrail(userName, _auditLogKey, $"Insert New Record, Key:[{EntityKeyToString(keyValues)}]");
                   
                }
                catch (Exception ex)
                {
                    ThrowException(ex);
                }

            }
            else
            {
                keyValues = GetPrimaryKeyValues(entity);
            }
            return entity;

        }

       

        public virtual Entity InitNew(string userName)
        {
            Entity record = (Entity)Activator.CreateInstance(typeof(Entity));
            return record;
        }

        
        public Entity Update(Entity entity, bool commitToDb, string userName)

        {
            
            var keyValues = GetPrimaryKeyValues(entity);
            Entity existingEntity = BaseGetEntityByKey(keyValues);
            if (existingEntity == null)
                ThrowException("Data tidak ditemukan");
           
            CheckStatusBeforeAction(EntityAction.Edit, existingEntity, userName);
            CheckEntityPermission(existingEntity, EntityAction.Edit, userName);

            BeforeInsertOrUpdate(entity, existingEntity, false, userName);
            SetLastUpdate(entity, userName, false);
            UpdateToDb(entity, userName);
            
            if (commitToDb)
            {
                try
                {
                    _context.SaveChanges();
                    AfterCommitInsertOrUpdate(entity, null, true, userName);
                    _auditContext.SaveAuditTrail(userName,_auditLogKey, $"Edit Record, Key:[{EntityKeyToString(keyValues)}]");
                }
                catch (Exception ex)
                {
                    ThrowException(ex);
                }

            }



            return entity;
        }


        #region Delete
        protected virtual void BeforeDelete(Entity existingEntity, string userName)
        {
            

        }

      

        protected virtual void AfterCommitDelete(Entity entity, string userName)
        {

        }



        protected virtual void DeleteFromDb(Entity entity, string userName)
        {
            if (entity == null)
                ThrowException("Object null tidak bisa disave ke database");
            if (_convertDeleteToUpdate)
            {
                if (!string.IsNullOrWhiteSpace(_statusField))
                {
                    var status = entity.GetProperty(_statusField);
                    if (status != null)
                        status.SetValue(entity, _deletedStatus);
                    _context.Update<Entity>(entity);
                    return;
                }
                ThrowException("Field status tidak didefinisikan");
            }
            else
                _context.Set<Entity>().Remove(entity);
        }


        private Entity DeleteByKey(bool commitToDb, string userName, params object[] keyValues)
        {
            var entity = BaseGetEntityByKey(keyValues);

            if (entity == null)
                ThrowException("Data tidak ditemukan");
            CheckStatusBeforeAction(EntityAction.Delete, entity, userName);
            CheckEntityPermission(entity, EntityAction.Delete, userName);         
            BeforeDelete(entity, userName);           
            SetLastUpdate(entity, userName, false);
            DeleteFromDb(entity, userName);
            if (commitToDb)
            {
                try
                {
                    _context.SaveChanges();
                    if (!_convertDeleteToUpdate)
                    {
                        if (GetEntityByKey(userName, keyValues) != null)
                            ThrowException("Gagal hapus record");
                    }
                    AfterCommitDelete(entity, userName);
                    string Id = EntityKeyToString(keyValues);
                    _auditContext.SaveAuditTrail(userName, _auditLogKey, $"Delete Record, Key:[{Id}]");
                }
                catch (Exception ex)
                {
                    ThrowException(ex);
                }

            }


            return entity;
        }

        public Entity DeleteById(string Id,bool commitToDb, string userName)
        {
            var keyValues = StringToEntityKey(Id);
            return DeleteByKey(commitToDb, userName, keyValues);
        }

        public Entity Delete(Entity entity,bool commitToDb, string  userName)
        {
            var keyValues = GetPrimaryKeyValues(entity);
            return DeleteByKey(commitToDb, userName, keyValues);
        }

        #endregion
        
        #region Approve

        protected virtual void BeforeApprove(Entity entity, string userName)
        {
            
        }

        

        protected virtual void AfterCommitApprove(Entity entity, string userName)
        {

        }

        protected virtual void ApproveToDB(Entity entity, string userName)
        {   
            if (!string.IsNullOrWhiteSpace(_statusField))
            {
                var propertyStatus = entity.GetProperty(_statusField);
                if (propertyStatus != null)
                propertyStatus.SetValue(entity, _approvedStatus);
            }
            _context.Update(entity);
        }


        public Entity Approve(Entity entity, bool commitToDb, string userName)
        {

            var keyValues = GetPrimaryKeyValues(entity);
            if (keyValues == null || keyValues.Length <= 0)
                ThrowException("Id tidak valid");
            return ApproveByKey(commitToDb, userName, keyValues);
        }

        public Entity Approve(string Id, bool commitToDb, string userName)
        {

            var keyValues = StringToEntityKey(Id);
            if (keyValues == null || keyValues.Length <= 0)
                ThrowException("Id tidak valid");
            return ApproveByKey(commitToDb, userName, keyValues);
        }

        protected Entity ApproveByKey(bool commitToDb, string userName,object[] keyValues)
        {
           
            //var keyValues = GetPrimaryKeyValues(entity);
            Entity entity = BaseGetEntityByKey(keyValues);
            return ApproveByEntity(entity,commitToDb,userName);
        }

        protected Entity ApproveByEntity(Entity entity, bool commitToDb, string userName)

        {

            //var keyValues = GetPrimaryKeyValues(entity);
            if (entity == null)
                ThrowException("Data tidak ditemukan");
            CheckStatusBeforeAction(EntityAction.Approve, entity, userName);
            CheckEntityPermission(entity, EntityAction.Approve, userName);
            BeforeApprove(entity, userName);
            SetLastUpdate(entity, userName, false);
            SetLastStatus(entity, Constants.TransactionStatusApproved);
            ApproveToDB(entity, userName);
           


            if (commitToDb)
            {
                try
                {
                    _context.SaveChanges();
                    AfterCommitApprove(entity, userName);
                   
                    _auditContext.SaveAuditTrail(userName, _auditLogKey, $"Approve Record, Key:[{EntityKeyToString(GetPrimaryKeyValues(entity))}]");
                }
                catch (Exception ex)
                {
                    ThrowException(ex);
                }

            }



            return entity;
        }
        #endregion

        #region Cancel Approve

        protected virtual void BeforeCancelApprove(Entity entity, string comment, string userName)
        {
            
        }

       

        protected virtual void AfterCommitCancelApprove(Entity entity, string userName)
        {

        }

        protected virtual void CancelApproveToDB(Entity entity, string userName)
        {
            if (!string.IsNullOrWhiteSpace(_statusField))
            {
                var propertyStatus = entity.GetProperty(_statusField);
                if (propertyStatus != null)
                    propertyStatus.SetValue(entity, _canceledStatus);
            }
            _context.Update(entity);
        }

        public Entity CancelApprove(Entity entity, string comment, bool commitToDb, string userName)
        {
            
            var keyValues = GetPrimaryKeyValues(entity);
            if (keyValues == null || keyValues.Length <= 0)
                ThrowException("Id tidak valid");
            return CancelApproveByKey(comment, commitToDb, userName, keyValues);
        }

        public Entity CancelApprove(string Id, string comment, bool commitToDb, string userName)
        {

            var keyValues = StringToEntityKey(Id);
            if (keyValues == null || keyValues.Length <= 0)
                ThrowException("Id tidak valid");
            if (string.IsNullOrWhiteSpace(comment))
                ThrowException("Alasan cancel approve tidak boleh kosong");
            return CancelApproveByKey(comment, commitToDb, userName, keyValues);
        }

        protected Entity CancelApproveByKey(string comment, bool commitToDb, string userName,object[] keyValues)
        {
           
            Entity entity = BaseGetEntityByKey(keyValues);
            return CancelApproveByEntity(entity, comment, commitToDb, userName);
        }

        protected Entity CancelApproveByEntity(Entity entity, string comment, bool commitToDb, string userName)
        {
            if (entity == null)
                ThrowException("Data tidak ditemukan");
           
            
            CheckStatusBeforeAction(EntityAction.Cancel, entity, userName);
            CheckEntityPermission(entity, EntityAction.Cancel, userName);
            BeforeCancelApprove(entity, comment, userName);
            SetLastUpdate(entity, userName, false);
            SetLastStatus(entity, Constants.TransactionStatusCanceled);
            CancelApproveToDB(entity, userName);
            
            if (commitToDb)
            {
                try
                {
                    _context.SaveChanges();
                    AfterCommitCancelApprove(entity, userName);
                    _auditContext.SaveAuditTrail(userName, _auditLogKey, $"Cancel Approve Record, Key:[{EntityKeyToString(GetPrimaryKeyValues(entity))}]");
                }
                catch (Exception ex)
                {
                    ThrowException(ex);
                }

            }



            return entity;
        }
        #endregion



        protected Entity GetExistingEntity(Entity entity)
        {   
            return BaseGetEntityByKey(GetPrimaryKeyValues(entity));
        }


        protected void ThrowException(Exception exception)
        {
            var message = $"[Exception Source:{_auditLogKey}]{ExceptionMessage.GetAllExceptionMessage(exception)}";
            throw new BaseException(message);
        }

        protected void ThrowException(string message)
        {
           
            throw new BaseException($"[Exception Source:{_auditLogKey}]{message}");
        }

        private PropertyInfo GetStatusField(Entity entity)
        {
            PropertyInfo propertyInfo = null;
            if (!string.IsNullOrWhiteSpace(_statusField))
            {
                propertyInfo = entity.GetProperty(_statusField);
                
            }
            return propertyInfo;
        }
        public bool IsValidAction(EntityAction entityAction, Entity entity)
        {
            if (_allowedStatusForAction == null || _allowedStatusForAction.Count <= 0)
                return true;
            var allowedAction = _allowedStatusForAction[entityAction];
            if (allowedAction == null)
                return false;

            string status = string.Empty;
            var statusProperty = GetStatusField(entity);
            if (statusProperty != null)
                status = statusProperty.GetValue(entity).ToString();

            if (allowedAction.Contains(status))
                return true;
            return false;
        }

        public bool IsValidAction(string mode, Entity entity)
        {
            if (string.IsNullOrWhiteSpace(mode))
                return true;
            if (_allowedStatusForAction == null || _allowedStatusForAction.Count <= 0)
                return true;
            if (Enum.TryParse(mode, out EntityAction entityAction))
                return IsValidAction(entityAction, entity);
            return false;
        }


        public List<string> GetValidActions(Entity entity)
        {
            if (_allowedStatusForAction == null || _allowedStatusForAction.Count <= 0)
                return new List<string> { "All" };

            string status = string.Empty;
            var statusProperty = GetStatusField(entity);
            if (statusProperty != null)
                status = statusProperty.GetValue(entity).ToString();
            


            List<string> result = new List<string>();
            foreach(var key in _allowedStatusForAction.Keys)
            {
                var allowed = _allowedStatusForAction[key];
                if (!StandardUtility.IsEmptyList(allowed))
                {
                    if (allowed.Contains(status))
                        result.Add(key.ToString());
                }
            }
            return result;
        }


        public virtual BulkUploadResponse Upload(List<Entity> entities, string userName, string deviceId)
        {
            return new BulkUploadResponse();
        }
    }

    //public class BaseServiceWF<Entity, Ctx>: BaseService<Entity, Ctx>
    //    where Entity : class
    //    where Ctx : DbContext
    //{
       
    //    protected WorkflowService _workflowService;
    //    protected string _wfTransNoField = "WFDOCTRANSNO";
    //    protected string _wfStatusIDField = "WFDOCSTATUS";
    //    protected string _wfStatusTextField = "WFDOCSTATUSTEXT";
    //    protected string _wfDocTypeField = "WFDOCTYPE";
    //    protected string _wfLastActivityIDField = "WFACTIVITY";
    //    protected string _wfLastActivityNameField = "WFACTIVITYNAME";


    //    public BaseServiceWF(Ctx ctx, AuditContext auditContext, AuthorizationService authorizationService, IMapper mapper, WorkflowService workflowService)
    //        :base(ctx,auditContext,authorizationService,mapper)
    //    {
    //        _workflowService = workflowService;
            
    //    }

    //    protected void SetDocType(Entity entity, string wfDocType)
    //    {

    //        var docType = entity.GetProperty(_wfDocTypeField);
    //        if (docType != null)
    //            docType.SetValue(entity, wfDocType);

            
    //    }

    //    protected string GetDocType(Entity entity)
    //    {

    //        var docType = entity.GetPropertyValue(_wfDocTypeField);
    //        if (docType == null) return string.Empty;
    //        return (string)docType;
    //    }

    //    public virtual void WFAfterSendApproval(Entity entity, ApprovalData approvalData, string userName)
    //    {

    //    }

    //    public virtual void WFBeforeSendApproval(Entity entity, ApprovalData approvalData, string userName)
    //    {
    //        if (_workflowService == null)
    //            ThrowException("Dokumen ini tidak dikonfigurasi untuk menggunakan workflow");
    //        //var docType = GetDocType(entity);
    //        //if (string.IsNullOrWhiteSpace(docType))
    //        //    ThrowException("Dokumen ini tidak dikonfigurasi untuk menggunakan workflow");

            
    //    }

    //    private void WFUpdateStatusToDocument(Entity entity, bool insertMode, Document document)
    //    {

    //        if (!string.IsNullOrWhiteSpace(_wfTransNoField))
    //        {
    //            var propertyWFTransNo = entity.GetProperty(_wfTransNoField);
    //            if (propertyWFTransNo != null)
    //                propertyWFTransNo.SetValue(entity, document.DocTransNo);
    //        }

    //        if (!string.IsNullOrWhiteSpace(_wfStatusIDField))
    //        {
    //            var propertyWFStatusID = entity.GetProperty(_wfStatusIDField);
    //            if (propertyWFStatusID != null)
    //                propertyWFStatusID.SetValue(entity, document.DocStatus);
    //        }

    //        if (!string.IsNullOrWhiteSpace(_wfStatusTextField))
    //        {
    //            var propertyWFStatusText = entity.GetProperty(_wfStatusTextField);
    //            if (propertyWFStatusText != null)
    //            {
    //                propertyWFStatusText.SetValue(entity, document.DocStatusText);
    //            }
                    
    //        }

    //        if (!string.IsNullOrWhiteSpace(_wfLastActivityIDField))
    //        {
    //            var propertyWFActivityID = entity.GetProperty(_wfLastActivityIDField);
    //            if (propertyWFActivityID != null)
    //                propertyWFActivityID.SetValue(entity, document.CurrentActivity);
    //        }

    //        if (!string.IsNullOrWhiteSpace(_wfLastActivityNameField))
    //        {
    //            var propertyWFActivityName = entity.GetProperty(_wfLastActivityNameField);
    //            if (propertyWFActivityName != null)
    //                propertyWFActivityName.SetValue(entity, document.CurrentActivityName);
    //        }



    //        if (!string.IsNullOrWhiteSpace(_wfDocTypeField))
    //        {
    //            var propertyWFDocType = entity.GetProperty(_wfDocTypeField);
    //            if (propertyWFDocType != null)
    //                propertyWFDocType.SetValue(entity, document.DocType);
    //        }

            


    //        SetLastUpdate(entity, document.LastUpdateUser, insertMode);
    //        _context.Update(entity);            
    //        _context.SaveChanges();
    //    }
    //    public void WFSendApprovalByKey(ApprovalData approvalData, string userName, params object[] keyValues)
    //    {
    //        Entity entity = GetEntityByKey(userName, keyValues);
    //        if (entity == null)
    //            ThrowException("Data tidak ditemukan");
    //        try
    //        {
    //            var wfTransNoField = entity.GetProperty(_wfTransNoField);
    //            if (wfTransNoField == null)
    //                ThrowException("Dokumen belum dikonfigurasi untuk menggunakan workflow [WFDOCTRANSNO]");


    //            long.TryParse(wfTransNoField.GetValue(entity).ToString(), out long wfTransNo);
    //        }
    //        catch { }

    //        WFBeforeSendApproval(entity, approvalData, userName);
    //        var result = _workflowService.SendApproval(WFGenerateDocument(entity,userName),userName,approvalData);
    //        WFUpdateStatusToDocument(entity, approvalData.NewRecord, result);                       
    //        _auditContext.SaveAuditTrail(_auditLogKey, $"Send Approval Code '{approvalData.ActionCode}' to '{EntityKeyToString(keyValues)}'", userName);
    //        WFAfterSendApproval(entity, approvalData, userName);

    //    }

        
    //    public void WFSendApproval(Entity entity, ApprovalData approvalData, bool saveDataBeforeApproval, string userName)
    //    {

    //        if (_workflowService == null)
    //            ThrowException("Dokumen ini tidak dikonfigurasi untuk menggunakan workflow");
    //        object[] keyValues;
    //        if (saveDataBeforeApproval)
    //        {
    //            bool insertMode = (GetExistingEntity(entity) == null);
               
    //            if (insertMode)
    //                Insert(entity, true, userName, out keyValues);
    //            else
    //            {
    //                Update(entity, true, userName);
    //            }
    //        }

            

    //        try
    //        {
    //            var wfTransNoField = entity.GetProperty(_wfTransNoField);
    //            if (wfTransNoField == null)
    //                ThrowException("Dokumen belum dikonfigurasi untuk menggunakan workflow [WFDOCTRANSNO]");


    //            long.TryParse(wfTransNoField.GetValue(entity).ToString(), out long wfTransNo);
    //        }
    //        catch { }

            
    //        WFBeforeSendApproval(entity, approvalData, userName);           
    //        var result = _workflowService.SendApproval(WFGenerateDocument(entity, userName), userName, approvalData);
    //        WFUpdateStatusToDocument(entity, approvalData.NewRecord, result);
    //        _auditContext.SaveAuditTrail(_auditLogKey, $"Send Approval Code '{approvalData.ActionCode}' to '{EntityKeyToString(GetPrimaryKeyValues(entity))}'", userName);
    //        WFAfterSendApproval(entity, approvalData, userName);

    //    }


    //    protected virtual Document WFGenerateDocument(Entity entity, string userName)
    //    {
    //        ThrowException("Not Implemented Yet");
    //        return null;
    //    }

    //    public virtual string GetNotificationContenBody(Entity entity)
    //    {
    //        return string.Empty;
    //    }
       
        

    //    public List<WorkflowTransactionHistory> GetApprovalHistory(Entity entity)
    //    {
    //        if (entity == null)
    //            return new List<WorkflowTransactionHistory>();

    //        long wfTransNo = 0;
    //        if (!string.IsNullOrWhiteSpace(_wfTransNoField))
    //        {
    //            var propertyWFTransNo = entity.GetProperty(_wfTransNoField);
    //            if (propertyWFTransNo != null)
    //                long.TryParse(propertyWFTransNo.GetValue(entity).ToString(), out wfTransNo);
    //        }
    //        if (wfTransNo <= 0)
    //            return new List<WorkflowTransactionHistory>();

    //        return _workflowService.GetApprovalHistories(wfTransNo).ToList();
    //    }


    //    public List<WorkflowAction> GetNextActions(Entity entity, string userName)
    //    {
    //        if (entity == null)
    //            return new List<WorkflowAction>();

    //        long wfTransNo = 0;
    //        if (!string.IsNullOrWhiteSpace(_wfTransNoField))
    //        {
    //            var propertyWFTransNo = entity.GetProperty(_wfTransNoField);
    //            if (propertyWFTransNo != null)
    //                long.TryParse(propertyWFTransNo.GetValue(entity).ToString(), out wfTransNo);
    //        }
    //        if (wfTransNo <= 0)
    //            return new List<WorkflowAction>();

    //        return _workflowService.GetNextActions(wfTransNo,userName).ToList();
    //    }


    //    public virtual Entity GetEntityByWFTransNo(long wfDocTransNo)
    //    {
    //        ThrowException("Not Implemented Yet");
    //        return null;
    //    }

       
    //}
    public class ObjectList<Entity>
        where Entity : class
    {
        public IEnumerable<Entity> Data { get; set; }
        public int AllRecordCount { get; set; }
        public int PageCount { get; set; }

        public ObjectList()
        { }

        private void Init()
        {
            PageCount = 0;
            AllRecordCount = 0;
        }
       

        public void ConvertFromList(IQueryable<Entity> data, int pageNo, int pageSize)
        {
            Init();
            if (data == null)
                return;
         
            AllRecordCount = data.Count();
            if (pageSize <= 0)
                PageCount = 1;
            else
                PageCount = (int)Math.Ceiling((decimal)AllRecordCount / pageSize);
            Data = data.GetPaged(pageNo, pageSize).Results;
        }



        public ObjectList<OtherViewModel> ConvertTo<OtherViewModel,Context>(BaseMapper<Entity, OtherViewModel> entityMapper)
            where OtherViewModel : class
            where Context: DbContext
        {
            var result = new ObjectList<OtherViewModel>
            {
                AllRecordCount = AllRecordCount,
                PageCount = PageCount
            };
            if (entityMapper != null && AllRecordCount > 0)
                result.Data = entityMapper.ToViewModelList(Data);
            return result;
        }
    }

    public enum EntityAction
    {
        View = 0,
        Add,
        Edit,
        Delete,
        Approve,
        Cancel
    }
}
