[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgGruposJS = {
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url)
        },
       submit: function () {
            debugger
            var obj = ApiClient.SerializeObject("#AddForm");
           if (obj != undefined) {
               var validar = CfgGruposJS.ValidateCampos(obj);              
               if (validar == true)
                {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }            
            
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Grupo creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgGruposGrid')).reload();
        },
        onError: function (data) {
            //debugger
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
            if (obj != undefined) {
                var validar = CfgGruposJS.ValidateCampos(obj);
                //campos diligenciados 
                if (validar == true) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }
            
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Grupo Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgGruposGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
     initDatePicker: function (options) {
        if (options === null) {
            options = {
                minDate: moment("01/01/1900"),
                maxDate: moment().add(5, 'years'),
            };
        }

        $("._dateFormatField").datetimepicker(
            {
                format: "DD/MM/YYYY",
                minDate: options.minDate,
                maxDate: options.maxDate,
                showTodayButton: true,
                showClose: true,
                useStrict: true,
                locale: 'es'
            });
    },
    ValidateCampos: function (data) {
        if (data.nombre == "0") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        //campos diligenciados
        return true;

    },
    GruposDeptos: {
        url: '',
        apiUrl: '',
        apiToken: '',
        idGrupos: '',
        open: function (id) {
            debugger
            this.idGrupos = id;
            this.url = '/CfgGrupos/GruposDeptos';
            jsUtils.openModal('', this.url + '/' + id);

        },
        revisar: function () { console.log("Entro a revisar"); },
        submit: function (id, check) {
            debugger
            var obj = {
                IdCfgGrupos: this.idGrupos,

                activo: check.checked,
                id: id
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asignó correctamente el Depatamento al Grupo");
        },
    },
    onError: function (data) {
        jsUtils.showAlert("error", data.responseText); return null;
    }
}