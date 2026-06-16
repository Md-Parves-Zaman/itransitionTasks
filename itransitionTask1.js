const strings = process.argv.slice(2);

if (strings.length === 0) {
    console.log("");
    process.exit(0);
}

if (strings.length === 1) {
    console.log(strings[0]);
    process.exit(0);
}

const shortest = strings.reduce((a, b) =>
    a.length <= b.length ? a : b
);

let longest = "";

for (let len = shortest.length; len > 0; len--) {
    let found = false;

    for (let start = 0; start <= shortest.length - len; start++) {
        const sub = shortest.substring(start, start + len);

        if (strings.every(str => str.includes(sub))) {
            longest = sub;
            found = true;
            break;
        }
    }

    if (found) break;
}

console.log(longest);