[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgEtapaJS = {
    idEtapa: '',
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
                var validar = CfgEtapaJS.ValidateCampos(obj);
                if (validar == true) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }

        },
        onSuccess: function (data) {
            debugger
            jsUtils.showAlert("success", "Etapa creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgEtapaGrid')).reload();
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
                var validar = CfgEtapaJS.ValidateCampos(obj);
                //campos diligenciados 
                if (validar == true) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }

        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Etapa Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgEtapaGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    initDatePicker: function (options) {
        debugger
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
            if (data.Codigo == "0") {
                jsUtils.showAlert("error", "Todo los campos son obligatorios");
                return false;
           }
           if (data.Nombre == "") {
               jsUtils.showAlert("error", "Todo los campos son obligatorios");
               return false;
           }
            if (data.FechaInicial == "") {
                jsUtils.showAlert("error", "Todo los campos son obligatorios");
                return false;
            }
            if (data.FechaFinal == "") {
                jsUtils.showAlert("error", "Todo los campos son obligatorios");
                return false;
            }
            if (data.DiasNotificaAnt == "") {
                jsUtils.showAlert("error", "Todo los campos son obligatorios");
                return false;
           }
           if (data.IdCfgPeriodo == "") {
               jsUtils.showAlert("error", "Todo los campos son obligatorios");
               return false;
           }
        
        //campos diligenciados
        return true;

    },    
    TipoAuditorias: {
        url: '',
        apiUrl: '',
        apiToken: '',
        idEtapa: '',
        open: function (id) {
            debugger
            this.idEtapa = id;
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function (id, check) {
            debugger
            var obj = {
                idCfgEtapa: this.idEtapa,              
                activo: check.checked,
                id: id
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asignó correctamente el Tipo de Auditoria");
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },   
    EtapaGrupos: {
        url: '',
        apiUrl: '',
        apiToken: '',
        idEtapa: '',
        open: function (id) {
            debugger
            this.idEtapa = id;
            this.url = '/CfgEtapa/EtapaGrupos';
            jsUtils.openModal('', this.url + '/' + id);
            
        },
        submit: function (id, check) {
            debugger
            var obj = {
                idCfgEtapa: this.idEtapa,
                activo: check.checked,
                id: id
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asignó correctamente el Grupo a la Etapa");
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    onError: function (data) {
        //debugger
        jsUtils.showAlert("error", data.responseText); return null;
    }

}