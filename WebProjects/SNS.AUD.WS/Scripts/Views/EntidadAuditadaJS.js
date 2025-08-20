var EntidadAuditadaJS = {
    id: '',
    reload: function () {
        var grid = new MvcGrid(document.querySelector('#EntidadAuditadaGrid'));
        grid.query.set('id', this.id);
        grid.reload();
    },
    load: function (id,label) {
        this.id = id;
        $("#btn-add-auditada").removeAttr("disabled");
        $("#ttl-ea").text("Entidades Auditadas - " + label);
        var grid = new MvcGrid(document.querySelector('#EntidadAuditadaGrid'));
        grid.query.set('id', this.id);
        grid.reload();
    },
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            
            jsUtils.openModal('', this.url + '/' + EntidadAuditadaJS.id)
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Entidad Auditada creada");
            jsUtils.closeModal();
            EntidadAuditadaJS.reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    edit: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function () {
            debugger
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Entidad Auditada Actualizada");
            jsUtils.closeModal();
            EntidadAuditadaJS.reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}