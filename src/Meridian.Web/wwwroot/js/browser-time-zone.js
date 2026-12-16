// Returns the browser's IANA time zone id, for example "America/Sao_Paulo".
export function getTimeZoneId() {
    return Intl.DateTimeFormat().resolvedOptions().timeZone;
}
