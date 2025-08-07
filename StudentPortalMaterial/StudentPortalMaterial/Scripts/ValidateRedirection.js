function getHostFromUrl(url) {
    try {
        var parsedUrl = new URL(url);
        return parsedUrl.host;
    } catch (error) {
        return false;
    }
}

document.addEventListener("DOMContentLoaded", function (event) {
    var anchors = document.querySelectorAll('a');
    anchors.forEach(function (anchor) {
        anchor.addEventListener('click', function (event) {
            var url = anchor.href, target = anchor.getAttribute("target"), host = getHostFromUrl(url), customMessage = "Are you sure you want to leave this page?";
            if (anchor.getAttribute("href") == '#' || anchor.getAttribute("href") == '') {
                event.preventDefault();
                return
            }
            if (target == null || target == undefined || target == "") {
                target = "_Self";
            }
            if (!host) {
                event.preventDefault();
                return
            }
            if (url.includes("glauniversity.in") || url.includes('localhost')) {
                window.open(url, target);
                return;
            } else {
                customMessage = "You are about to redirect " + host + ", Do you wish to proceed?";
                var flag = confirm(customMessage);
                if (flag) {
                    window.open(url, target);
                } else {
                    event.preventDefault();
                    return;
                }
            }
            if (anchor.getAttribute("href").includes("mailto:") == true || anchor.getAttribute("href").includes("tel:") == true) {
                return true;
            }
        });
    });
});