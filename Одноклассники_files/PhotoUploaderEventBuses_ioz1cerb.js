define(["OK/EventBus","OK/EventFactoryForEventBus"],function(T,U){
var O = {};"use strict";var _="photoUploaderEvents";var P=T.EventBus.factory(_);var o=P("photoUploadStart");var E=P("uploadProgress");var a=P("photoUploaded");var A=P("photoUploadedWithDelayedSave");var D=P("photoUploadError");var t=P("photoAllocated");var L=P("photoCreated");var e=P("photoListUploadStart");var r=P("photoListUploaded");O.PHOTO_ALLOCATED=t;O.PHOTO_CREATED=L;O.PHOTO_LIST_UPLOADED=r;O.PHOTO_LIST_UPLOAD_START=e;O.PHOTO_UPLOADED=a;O.PHOTO_UPLOADED_WITH_DELAYED_SAVE=A;O.PHOTO_UPLOAD_ERROR=D;O.PHOTO_UPLOAD_START=o;O.PhotoUploaderEventBusesPrefix=_;O.UPLOAD_PROGRESS=E
return O;
});
//# sourceMappingURL=PhotoUploaderEventBuses_ioz1cerb.js.map
