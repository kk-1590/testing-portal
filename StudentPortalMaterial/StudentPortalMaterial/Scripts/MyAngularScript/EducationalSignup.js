
app.controller("NewSignup", function ($scope, myService)
{
    $scope.lcourse = [];
    $scope.lpre = [];
    $scope.lbranch = [];
    $scope.lsem = [];
    $scope.lmin = [];
    $scope.ldis = [];
    $scope.lcat = [];
    $scope.lyear = [];
    $scope.lcatm = ["GEN", "OBC", "ST", "SC", "MIN"];
    $scope.lbasic = [];
    $scope.lboard = [];
    $scope.ElgMsg = "";
    $scope.Exam = "";
    $scope.rlx = "0";


    var yr = new Date().getFullYear();
    $scope.lyear.push("Awaited");
    for (var i = yr; i >= 1975; i--) {
        $scope.lyear.push(i);
    }
    var User = {
        Text: $scope.studyMode,
        Value: ""
    };
    var Path = "/NewAdmission/LoadBasic";
    var getData = myService.UserLogin(User, Path);
    getData.then(function (d) {
        $scope.lbasic = d.data.lb;
        $scope.lpre = d.data.lpre;
        if ($scope.lpre.length == 0) {
            $("#courseRegister").show();
        }
    });
    $scope.studyModeChange = function () {
        $scope.ElgMsg = "";
        $scope.lcat = [];
        $scope.lcourse = [];
        $scope.lbranch = [];
        $scope.lsem = [];
        $scope.lmin = [];
        $scope.ldis = [];
        $scope.lcat = [];
        
        var User = {
            Text: $scope.studyMode,
            Value: ""
        };
        var Path = "/NewAdmission/StudyModeChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.lcourse = d.data;
            $scope.course = "";
        });
    }
    $scope.courseChange = function () {
        $scope.ElgMsg = "";
        $scope.lcat = [];
        $scope.lbranch = [];
        $scope.lsem = [];
        $scope.lmin = [];
        $scope.ldis = [];
        var User = {
            Text: $scope.studyMode,
            Value: $scope.course
        };
        var Path = "/NewAdmission/CourseChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.lbranch = d.data.lbranch;
            $scope.lsem = d.data.lsem;
            $scope.branch = $scope.lbranch[0];
            if ($scope.lsem.length > 0) {
                $scope.addtype=$scope.lsem[0].Text;
            }
        });
    }
    $scope.branchChange = function () {
        $scope.ElgMsg = "";
        $scope.lsem = [];
        $scope.lmin = [];
        $scope.ldis = [];
        $scope.lcat = [];
        var User = {
            Type: $scope.studyMode,
            Course: $scope.course,
            Branch: $scope.branch
        };
        var Path = "/NewAdmission/BranchChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.lsem = d.data;
            if ($scope.lsem.length > 0) {
                $scope.addtype = $scope.lsem[0].Text;
            }
        });
    }
    $scope.addtypeChange = function () {
        $scope.ElgMsg = "";
        $scope.lmin = [];
        $scope.ldis = [];
        $scope.lcat = [];
        var User = {
            Type: $scope.studyMode,
            Course: $scope.course,
            Branch: $scope.branch,
            AddType: $scope.addtype
        };
        var Path = "/NewAdmission/AddTypeChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.lmin = d.data;
            if ($scope.lmin.length > 0) {
                $scope.minQua = $scope.lmin[0].Text;
            }
        });
    }
    $scope.minQualificationCh = function () {
        $scope.ElgMsg = "";
        $scope.lcat = [];
        $scope.ldis = [];
        $scope.lcat = [];
        var User = {
            Type: $scope.studyMode,
            Course: $scope.course,
            Branch: $scope.branch,
            AddType: $scope.addtype,
            MinQua: $scope.minQua
        };
        var Path = "/NewAdmission/MinQualificationChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.ldis = d.data;
            console.log(d.data);
            if ($scope.ldis.length > 0) {
                $scope.discipline = $scope.ldis[0].Text;
            }
        });
    }
    $scope.category = "";
    $scope.disciplineChange = function () {
        $scope.lcat = [];
        $scope.ElgMsg = "";
        if ($("#course").val() != "" && $("#branch").val() != "" && $("#addtype").val() != "" && $("#minQua").val() != "" && $("#discipline").val() != "") {
            $scope.lcat = $scope.lcatm;
        }
    }
    $scope.categoryChange = function () {
        var User = {
            Type: $scope.studyMode,
            Course: $scope.course,
            Branch: $scope.branch,
            AddType: $scope.addtype,
            MinQua: $scope.minQua,
            Category: $scope.category,
            Discipline: $scope.discipline,
            MinQuaText:$("#minQua option:selected").text()
        };
        var Path = "/NewAdmission/CategoryChange";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            console.log(d.data.ElgMsg);
            $scope.lboard = d.data.lboard;
            $scope.ElgMsg = d.data.ElgMsg;
            $scope.Exam = d.data.Exam;
            $scope.pcmPer = d.data.pcmPer;
            $scope.rlx = d.data.relaxPer;
        });
    }
    $scope.RegisterCourse = function () {
        console.log($scope.discipline);
        if (document.getElementById("board").value == "") {
            alert("Please Select Your " + $scope.Exam + " Board/University");
            document.getElementById("board").focus();
            return false;
        }
        if (document.getElementById("pyear").value == "") {
            alert("Please Select Your " + $scope.Exam + " Passing Year");
            document.getElementById("pyear").focus();
            return false;
        }
        if (document.getElementById("Percentage").value == "") {
            alert("Please Enter Your " + $scope.Exam + " Percentage");
            document.getElementById("Percentage").focus();
            return false;
        }
        if (parseFloat(document.getElementById("Percentage").value) >= 100) {
            alert("Please Enter Your Valid " + $scope.Exam + " Percentage");
            document.getElementById("Percentage").focus();
            return false;
        }
        if ($scope.pcmPer==true) {
            if (document.getElementById("PCM").value == "") {
                alert("Please Enter Your " + $scope.Exam + " PCM Percentage.\nPCM% = ((Physics+Chemistry+Math)/3)");
            document.getElementById("PCM").focus();
            return false;
            }
            if (parseFloat(document.getElementById("PCM").value) >= 100) {
                alert("Please Enter Your Valid " + $scope.Exam + " PCM Percentage");
                document.getElementById("PCM").focus();
                return false;
            }
        }
        if ($scope.rlx != "0")
            //Mathematics#2#per#pcm#5#0
            var minper=$scope.discipline.toString().split('#')[2];
            var minpcmper = $scope.discipline.toString().split('#')[3];
        if (document.getElementById("category").value == "ST" || document.getElementById("category").value == "SC") {
            if ($scope.rlx != "0" && $scope.rlx != "") {
                minper = (parseInt(minper) - parseInt($scope.rlx));
                if (parseInt(minpcmper) > 5) {
                    minpcmper = (parseInt(minpcmper) - parseInt($scope.rlx));
                }
            }
        }
        if (parseInt(document.getElementById("Percentage").value) != 0) {
            if (parseFloat(document.getElementById("Percentage").value.trim()) < parseInt(minper)) {
                alert('Sorry! Your Overall Percentage Can Not Be  < ' + minper);
                document.getElementById("Percentage").focus();
                return false;
            }
        }
        if (parseFloat(document.getElementById("PCM").value.trim()) < parseFloat(minpcmper)) {
            alert('Sorry! Your 12th PCM Percentage Can Not Be  < ' + minpcmper);
            document.getElementById("PCM").value = "";
            document.getElementById("PCM").focus();
            return false;
        }
        if ($scope.discipline.toString().split('#')[2] != '' && $scope.discipline.toString().split('#')[2] != '0') {
            var myages = getAge($scope.lbasic[0].DOB);
            if (parseFloat(myages) < parseFloat($scope.lbasic[0].DOB)) {
                alert('Sorry! Your Age Can Not Be < ' + $scope.discipline.toString().split('#')[2] + " Yrs.");
                
                return false;
            }
        }
        if (confirm('Are You Sure To Register Yourself In The Selected Course...')) {
            var User = {
                Type: $scope.studyMode,
                Course: $scope.course,
                Branch: $scope.branch,
                AddType: $scope.addtype,
                MinQua: $scope.minQua,
                MinQuaText: $scope.Exam,
                Category: $scope.category,
                Discipline: $scope.discipline,
                DisciplineText: $("#discipline option:selected").text(),
                MinQuaText: $("#minQua option:selected").text(),
                BoardUniversity: $("#board option:selected").text(),
                PassingYear: $("#pyear option:selected").text(),
                Percentage:$("#Percentage").val(),
                PCMPercentage: $("#PCM").val()
            };
            var Path = "/NewAdmission/RegisterInCourse";
            var getData = myService.UserLogin(User, Path);
            getData.then(function (d) {
                if (d.data.toString().indexOf("Ok") != -1) {
                    alert('You Have Registered Yourself In This Course Successfully');
                    window.location = d.data.toString().replace("Ok:","");
                }
                else {
                    alert(d.data);
                }
            });
        }
    }
});

function getAge(birth) {
    var parts = birth.toString().split('/');
    var mydate = new Date(parts[2], parts[0] - 1, parts[1]);
    var today = new Date();
    var nowyear = today.getFullYear();
    var nowmonth = 12;
    var nowday = 31;

    var birthyear = mydate.getFullYear();
    var birthmonth = mydate.getMonth();
    var birthday = mydate.getDate();

    var age = nowyear - birthyear;
    var age_month = nowmonth - birthmonth;
    var age_day = nowday - birthday;

    if (age_month < 0 || (age_month == 0 && age_day < 0)) {
        age = parseInt(age) - 1;
    }
    return (age);

}