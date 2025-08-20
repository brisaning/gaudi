var EntidadVerificadoraJS = {
    id: '',
    reload: function () {
        var grid = new MvcGrid(document.querySelector('#EntidadVerificadoraGrid'));
        grid.query.set('id', this.id);
        grid.reload();
    },
    load: function (id, label) {
        this.id = id;
        $("#btn-add-verificadora").removeAttr("disabled");
        $("#ttl-ev").text("Entidades Verificadoras - " + label);
        var grid = new MvcGrid(document.querySelector('#EntidadVerificadoraGrid'));
        grid.query.set('id', this.id);
        grid.reload();
    },
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url + '/' + EntidadVerificadoraJS.id)
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Entidad Verificadora creada");
            jsUtils.closeModal();
            EntidadVerificadoraJS.reload();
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
            jsUtils.showAlert("success", "Entidad Verificadora Actualizada");
            jsUtils.closeModal();
            EntidadVerificadoraJS.reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}