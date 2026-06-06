define(["OK/EventBus","OK/EventFactoryForEventBus"],function(P,L){
var E = {};"use strict";var o="actionsInPhotoPicker";var _=P.EventBus.factory(o);var t=_("photoPickerPhotoIds");var e=_("photoPickerChatAvatar");var r=_("photoPickerPhotoFiles");var O=_("photoPickerPhotoFilesOld");var a=_("photoPickerUploadDnd");var v=_("photoPickerClose");var A=_("changeAvatarShow");var C=_("photoPickerShow");E.CLOSE_PICKER=v;E.PhotoPickerEventBusesPrefix=o;E.SELECT_CHAT_AVATAR=e;E.SELECT_PHOTO_FILE=r;E.SELECT_PHOTO_FILE_OLD=O;E.SELECT_PHOTO_IDS=t;E.SHOW_CHANGE_AVATAR=A;E.SHOW_PICKER=C;E.UPLOAD_DND_FILE=a
return E;
});
//# sourceMappingURL=PhotoPickerEventBuses_krk5gced.js.map
