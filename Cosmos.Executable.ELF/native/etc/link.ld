ENTRY(_cosmos_entry)

SECTIONS
{
    /* Place the standalone C binary at a fixed non-colliding virtual address */
    . = 0x10000000;

    .text : ALIGN(4K) {
        *(.text .text.*)
    }

    .rodata : ALIGN(4K) {
        *(.rodata .rodata.*)
    }

    .rela.dyn : ALIGN(8) {
        *(.rela.dyn)
        *(.rela.*)
    }

    .dynamic : ALIGN(8) {
        *(.dynamic)
    }

    .got : ALIGN(8) {
        *(.got)
        *(.got.plt)
    }

    .data : ALIGN(4K) {
        *(.data .data.*)
    }

    .bss : ALIGN(4K) {
        *(COMMON)
        *(.bss .bss.*)
    }
}