document.addEventListener("DOMContentLoaded", () => {
    const success = document.body.dataset.success;
    const error = document.body.dataset.error;
    if (success && window.Swal) Swal.fire({ icon: "success", title: success, timer: 1800, showConfirmButton: false });
    if (error && window.Swal) Swal.fire({ icon: "error", title: error });
});
