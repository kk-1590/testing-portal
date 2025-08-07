

app.controller('ProfileCtrl', function ($scope, myService) {
    $scope.Dues = [];
    $scope.Message = "Hello World";
    $scope.tableAfterAdd = false;
    $scope.sendForm = function () {
        $scope.msg = "Form Validated";
    };
    $scope.model1 = {
        startDate: null,
        endDate: null
    }
    $scope.plusvalue = [];
    $scope.ph_numbr = /^\+?\d{10}$/;
    $scope.text = 'me@example.com';
    $scope.emailFormat = /^[a-z]+[a-z0-9._]+@[a-z]+\.[a-z.]{2,5}$/;
    $scope.Type = ["Student", "Service", "Business", "Other"]
    $scope.changeType = function (index) {
        var Type = $("#txt_sibprofile").val();
        if (Type == "Student") {
            $scope.StudenType = ["Class-I", "Class-II", "Class-III", "Class-IV", "Class-V", "Class-VI", , "Class-VII", "Class-VIII", "Class-IX", "Class-X", "Class-XI", "Class-XII", "Diploma", "Graduate", "Post Graduate", "Doctrate", "UKG", "LKG"];
        }
        if (Type == "Service") {
            $scope.StudenType = ["Private", "Government"]
        }
        if (Type == "Other") {
            $scope.StudenType = ["Other"]
        }
        if (Type == "Business") {
            $scope.StudenType = ["Business"]
        }
    }
    $scope.PlusButton = function () {
        //$scope.tableAfterAdd = true;
        var type = $("#txt_ngsibtype").val();
        var name = $("#txt_sibname").val();
        var gen = $("#txt_ngsibgender").val();
        var email = $("#txt_sibemail").val();
        var comarr = eval($scope.plusvalue);
        var str = -1;
        for (var i = 0; i < comarr.length; i++) {
            if ((comarr[i].Type == type) && (comarr[i].Name == name) && (comarr[i].Gender == gen) && (comarr[i].Email == email)) {
                str = i;
            }
        }
        if (str == -1) {
            $scope.tableAfterAdd = true;
            $scope.plusvalue.push({
                "Type": $("#txt_ngsibtype").val(), "Name": $("#txt_sibname").val(), "Gender": $("#txt_ngsibgender").val(), "Profile": $("#txt_sibprofile").val(), "Type1": $("#txt_sibtype1").val(), "Dob": $("#sdob").val()
                , "Email": $("#txt_sibemail").val(), "Phone": $scope.ngsibphone
            })
            $("#txt_ngsibtype").val('');
            $("#txt_sibname").val('');
            $("#txt_ngsibgender").val('');
            $("#txt_sibprofile").val('');
            $("#txt_sibtype1").val('');
            $("#txt_sibdob").val('');
            $("#txt_sibemail").val('');
            $("#sdob").val('');
            $scope.ngsibphone = '';
        }
        else {
            swal("Alert","This Details Already Added. Please Try Another Details.")
            return false;
        }

    }
    $scope.Submit = function (tab) {
       
        if (tab == 'tab1') {
            document.getElementById('tab-2').click();
        }
        if (tab == 'tab2') {
            document.getElementById('tab-3').click();
        }
        if (tab == 'tab3') {
            document.getElementById('tab-4').click();
        }
    }
    $scope.Remove = function (user) {
        var index = $scope.plusvalue.indexOf(user);
        var comarr = eval($scope.plusvalue);
        swal({
            title: "Are you sure to delete?",
            text: "Once deleted, you will not be able to recover this!",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {

                var Path = "/MyAccount/DeleteSibling";
                var User = {
                    text:user
                };
                var getData = myService.UserLogin(User, Path);
                getData.then(function success(d) {
                    swal("Seccess", "Sibling details deleted successfully", "success");
                    $scope.LoadSibling();
                }, function error(d) {
                    console.log("Error in MyProfile submitSib Function");
                });
                
            } 
        });
        $scope.plusvalue.splice(index, 1);
        if (comarr.length < 1) {
            $scope.tableAfterAdd = false;

        }
    }
    $scope.submitSib = function () {
        var Path = "/MyAccount/SubmitSiblingNo";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            swal("Seccess", d.data, "success");
            $("#txt_ngsibtype").val('');
            $("#txt_sibname").val('');
            $("#txt_ngsibgender").val('');
            $("#txt_sibprofile").val('');
            $("#txt_sibtype1").val('');
            $("#txt_sibdob").val('');
            $("#txt_sibemail").val('');
            $("#sdob").val('');
            $scope.ngsibphone = '';
        }, function error(d) {
            console.log("Error in MyProfile submitSib Function");
        });
    }
    $scope.AddSibling = function () {
        if ($("#sdob").val()=="") {
            swal("Alert", "Please Select Date Of Birth");
            return false;
        }
        var Path = "/MyAccount/AddSibling";
        $scope.SData.DOB = $("#sdob").val();
        var User = $scope.SData;
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            swal("Seccess", d.data, "success");
            $("#txt_ngsibtype").val('');
            $("#txt_sibname").val('');
            $("#txt_ngsibgender").val('');
            $("#txt_sibprofile").val('');
            $("#txt_sibtype1").val('');
            $("#txt_sibdob").val('');
            $("#txt_sibemail").val('');
            $("#sdob").val('');
            $scope.ngsibphone = '';
            $scope.LoadSibling();
        }, function error(d) {
            console.log("Error in MyProfile AddSibling Function");
        });
    }
    $scope.slist = [];
    $scope.LoadSibling = function () {
        var Path = "/MyAccount/GetSiblingDetails";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.slist = d.data;
        }, function error(d) {
            console.log("Error in MyProfile LoadSibling Function");
        });
    }
    
    $scope.elist = [];
    $scope.LoadEducation = function () {
        var Path = "/MyAccount/LoadEducation";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.elist = d.data.edList;
        }, function error(d) {
            console.log(d.status);
            console.log(d.statusText);
            console.log(d.headers);
            console.log("Error in MyProfile LoadEducation Function");
        });
    }

    $scope.dlist = [];
    $scope.LoadDocument = function () {
        var Path = "/MyAccount/GetAllDocument";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.docList = d.data.list;
            $scope.baseurl = d.data.baseurl;
            $scope.highlight = d.data.highlight;
            $scope.LoadReUploaddDoc();
        }, function error(d) {
            console.log(d);
            console.log("Error in MyProfile GetDocuments Function");
        });

    }
    $scope.LoadReUploaddDoc = function ()
    {
        $('#load').show();
        var Path = "/MyAccount/GetReUploadDocument";
        var noP = "";
        var feeSt = myService.UserLogin(noP, Path);
        feeSt.then(function success(d)
        {
            $scope.docListRe = d.data;
            $('#load').hide();
            $scope.LoadRejectedDoc();
        }, function error(d)
        {
            console.log(d.data);
        });
    }
    $scope.LoadRejectedDoc = function ()
    {
        $('#load').show();
        var Path = "/MyAccount/GetRejectedDocument";
        var noP = "";
        var feeSt = myService.UserLogin(noP, Path);
        feeSt.then(function success(d)
        {
            $scope.docRej = d.data;
            $('#load').hide();
        }, function error(d)
        {
            console.log(d.data);
        });
    }
    $scope.deleteDoc = function (name, type, id)
    {
        swal({
            title: "Are You Sure To Delete " + name + " Document ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
     .then((willDelete) =>
     {
         if (willDelete)
         {
             var P3 = { P1: type, P2: id, P3: name };
             var Path = "/MyAccount/DeleteDocument";
             var getData3 = myService.UserLogin(P3, Path);
             getData3.then(function success(d)
             {
                 if (d.data.toString().indexOf("Successfully") != -1)
                 {
                     swal("Success", d.data, "success");
                     $scope.LoadDocument();
                 } else
                 {
                     swal("Alert", d.data);

                 }
             }, function error(d)
             {
                 console.log(d.data);
             });
         }
     });
    }
    $scope.FileUploadToServer = function (id, type, name,cat)
    {
        if ($('#type_' + id).val() == '')
        {
            swal("Alert", "Please Select " + name + " Type")
            $('#type_' + id).focus();
            return;
        }
        if ($('#file_' + id).val() == '')
        {
            swal("Alert", "Please Upload " + name + "")
            $('#file_' + id).focus();
            return;
        }
        swal({
            title: "Are You Sure To Upload " + name + "?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
    .then((willDelete) =>
    {
        if (willDelete)
        {
            var fileUpload = $("#file_" + id).get(0);
            var files = fileUpload.files;
            var test = new FormData();
            for (var i = 0; i < files.length; i++)
            {
                test.append(files[i].name, files[i]);
            }
            $.ajax({
                url: "/ImageUpload.ashx?type=NewAdDoc$" + type + "$" + name + "$" + $('#type_' + id).val()+"$"+cat,
                type: 'POST',
                data: test,
                cache: false,
                contentType: false,
                processData: false,
                success: function (file)
                {
                    $('#file_' + id).val("");

                    $scope.LoadDocument();
                }
            });
        }
    });

    }
    $scope.FileUploadToServerReUload = function (id, type, name, cat)
    {
        if ($('#type1_' + id).val() == '')
        {
            swal("Alert", "Please Select " + name + " Type")
            $('#type1_' + id).focus();
            return;
        }
        if ($('#file1_' + id).val() == '')
        {
            swal("Alert", "Please Upload " + name + "")
            $('#file1_' + id).focus();
            return;
        }
        swal({
            title: "Are You Sure To Upload " + name + "?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
    .then((willDelete) =>
    {
        if (willDelete)
        {
            var fileUpload = $("#file1_" + id).get(0);
            var files = fileUpload.files;
            var test = new FormData();
            for (var i = 0; i < files.length; i++)
            {
                test.append(files[i].name, files[i]);
            }
            $.ajax({
                url: "/ImageUpload.ashx?type=NewAdDoc$" + type + "$" + name + "$" + $('#type1_' + id).val() + "$" + cat,
                type: 'POST',
                data: test,
                cache: false,
                contentType: false,
                processData: false,
                success: function (file)
                {
                    $('#file1_' + id).val("");
                    swal("Success", name+' Uploaded Successfully', "success");
                    $scope.LoadDocument();
                }
            });
        }
    });

    }
    $scope.openP = function (type)
    {
        var rno = document.getElementById("rno").value;
        var refno = document.getElementById("refno").value;
        var docs_title = ["HIGHM", "HIGHC", "INTERM", "INTERC", "GRAD", "POST_GRAD", "TC", "CHAR_CERT", "AFF_A", "AFF_B", "UNDERTAKING", "MED_CERT", "GAP_CERT", "CAST_CERT", "OTHER", "PHOTO", "FORM", "UUID"];
        var docs_inside = ["HIGHSCHOOL/MARKSHEET", "HIGHSCHOOL/CERTIFICATE", "INTERMEDIATE/MARKSHEET", "INTERMEDIATE/CERTIFICATE", "GRADUATION", "POST_GRADUATION", "TC", "CHARACTER_CERTIFICATE", "AFF_A", "AFF_B", "AFF_C", "AFF_D", "AFF_E", "CASTE_CERT", "OTHER", "PHOTOS", "ADD_FORM", "UUID"];
       
        if (type.indexOf("SEM_") == -1)
        {
            var index = docs_title.indexOf(type);
            type = docs_inside[index];
        }
        else
        {
            type = "GRADUATION/" + type;
        }
        if (type != "PHOTOS")
        {
            url = $scope.baseurl + "/Students/office_docs/" + type + "/" + refno + ".pdf";
        } else
        {
            url = $scope.baseurl + "/Students/office_docs/" + type + "/" + refno + ".jpg";
        }
        openMyPayPopUp(url, 800, 400);
    }
    $scope.popup = function (url) {
        PopUpOpen(url,0,0);
    }
    $scope.getHighlight = function (docName)
    {
        return $scope.highlight.filter(r=>r == docName).length;
    }
    $scope.blist = [];
    $scope.LoadBasic = function () {
        var Path = "/MyAccount/GetStudentBasicDetails";
        var User = "";
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d) {
            $scope.blist = d.data.list;
            $scope.myabcid = d.data.AbcidTxt;
            //console.log(d.data);
        }, function error(d) {
            console.log("Error in MyProfile LoadBasic Function");
        });
    }
    $scope.LoadBasic();

    $scope.EditContact = function (roll,type)
    {
        if (type == 'ABC ID') {
            if ($("#ABCID").val() == '') {
                alert("Please Enter Your ABCID!!!");
                $("#ABCID").focus();
                return;
            }
        }

        if (type == 'Contact No')
        {
            if ($("#contact").val().length != 10)
            {
                alert("Please Enter Valid Contact Number.(10 Digits)");
                $("#contact").focus();
                return;
            }
        }
        if (type == 'Personal Email')
        {
            if ($("#pemail").val()=='' )
            {
                alert("Please Enter Your Peronal Email-Id");
                $("#pemail").focus();
                return;
            }
            if ($("#pemail").val().indexOf('.') == -1 || $("#pemail").val().indexOf('@')==-1)
            {
                alert("Please Enter Valid Peronal Email-Id");
                $("#pemail").focus();
                return;
            }
        }
        if (type == 'Mother Contact No') {
            if ($("#mcontact").val().length != 10) {
                alert("Please Enter Valid Mother`s Contact Number.(10 Digits)");
                $("#mcontact").focus();
                return;
            }
            if ($("#mcontact").val() == $scope.blist[0].FMobile || $("#mcontact").val() == $scope.blist[0].SMobile) {
                alert("Sorry! Mother`s Contact Number Must Be Different From Father`s and Student`s Contact Number");
                $("#mcontact").focus();
                return;
            }
        }
        if(confirm("Are You Sure To Update "+type+" ?")){
        var Path = "/MyAccount/UpdateContactNumber";
        var User = {
            P1: roll,
            P2: $("#contact").val(),
            P3: $("#pemail").val(),
            P4: type,
            P5: $("#ABCID").val(),
            P6: $("#mcontact").val()
        };
        var getData = myService.UserLogin(User, Path);
        getData.then(function success(d)
        {
            $scope.LoadBasic();
            alert(type + " Updated Successfully");
            $scope.flag = false;
            $scope.flag2 = false;
            $scope.flag5 = false;
        }, function error(d)
        {
            console.log("Error in MyProfile EditContact Function");
        });
       }
    }
})