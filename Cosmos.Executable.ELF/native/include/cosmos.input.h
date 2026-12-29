#pragma once
#include "cosmos.api.h"

typedef enum {
  KF_ENABLED = 1,
  KF_ALT     = 2,
  KF_SHIFT   = 4,
  KF_CTRL    = 8,
  KF_CAPS    = 16,  // caps lock
  KF_NUM     = 32,  // num lock
  KF_SCROLL  = 64,  // scroll lock
} KeyFlags;

typedef enum {
  KS_RELEASE,
  KS_PRESS,
} KeyState;

typedef enum
{
  CK_NoName,
  CK_Escape,
  CK_F1,
  CK_F2,
  CK_F3,
  CK_F4,
  CK_F5,
  CK_F6,
  CK_F7,
  CK_F8,
  CK_F9,
  CK_F10,
  CK_F11,
  CK_F12,
  CK_PrintScreen,
  CK_ScrollLock,
  CK_PauseBreak,
  CK_Backquote,
  CK_D1,
  CK_D2,
  CK_D3,
  CK_D4,
  CK_D5,
  CK_D6,
  CK_D7,
  CK_D8,
  CK_D9,
  CK_D0,
  CK_Minus,
  CK_Equal,
  CK_Backslash,
  CK_Backspace,
  CK_Tab,
  CK_Q,
  CK_W,
  CK_E,
  CK_R,
  CK_T,
  CK_Y,
  CK_U,
  CK_I,
  CK_O,
  CK_P,
  CK_LBracket,
  CK_RBracket,
  CK_Enter,
  CK_CapsLock,
  CK_A,
  CK_S,
  CK_D,
  CK_F,
  CK_G,
  CK_H,
  CK_J,
  CK_K,
  CK_L,
  CK_Semicolon,
  CK_Colon,
  CK_Apostrophe,
  CK_LowerThan,
  CK_BiggerThan,
  CK_ExclamationPoint,
  CK_LShift,
  CK_RShift,
  CK_OEM102,
  CK_OEM5,
  CK_Z,
  CK_X,
  CK_C,
  CK_V,
  CK_B,
  CK_N,
  CK_M,
  CK_Comma,
  CK_Period,
  CK_Slash,
  CK_LCtrl,
  CK_RCtrl,
  CK_LWin,
  CK_LAlt,
  CK_RAlt,
  CK_Spacebar,
  CK_AltGr,
  CK_RWin,
  CK_Menu,
  CK_Insert,
  CK_Home,
  CK_PageUp,
  CK_Delete,
  CK_End,
  CK_PageDown,
  CK_UpArrow,
  CK_DownArrow,
  CK_LeftArrow,
  CK_RightArrow,
  CK_NumLock,
  CK_NumDivide,
  CK_NumMultiply,
  CK_NumMinus,
  CK_Num7,
  CK_Num8,
  CK_Num9,
  CK_NumPlus,
  CK_Num4,
  CK_Num5,
  CK_Num6,
  CK_Num1,
  CK_Num2,
  CK_Num3,
  CK_Num0,
  CK_NumPeriod,
  CK_NumEnter,
  CK_Power,
  CK_Sleep,
  CK_Wake
} Key;

typedef enum {
  MS_ENABLED = 1,  // mouse enabled
  MS_LMB     = 2,  // left mouse button
  MS_MMB     = 4,  // middle mouse button
  MS_RMB     = 8,  // right mouse button
} MouseFlags;

typedef struct __cosmos_kbev_ {
  Key key;
  char kchr;
  KeyState state;
} KeyEvent;

typedef struct __cosmos_msinfo_ {
  MouseFlags flags;
  int delta; // scroll delta
} MouseInfo;

/*
  ========================================================================================

  Function declarations taken from the KeyboardManager class. 
  See https://cosmosos.github.io/api/Cosmos.Kernel.System.Input.KeyboardManager for more info.

  ========================================================================================  
*/

// Queries for extended key information in the form of bit flags.
managed extern KeyFlags kb_poll_flags(void);

// Queries for a queued key event. This call does not block the thread.
managed extern bool kb_rdkey(KeyEvent* ev);

// Queries for a queued key event. This variant will block the thread until a key is pressed.
managed extern KeyEvent kb_rdkeyb(void);

/*
  ========================================================================================

  Function declarations taken from the MouseManager class. 
  See https://cosmosos.github.io/api/Cosmos.Kernel.System.Input.MouseManager for more info.

  ========================================================================================  
*/

managed extern void ms_poll_info(MouseInfo* info);

// Gets the position of the mouse.
managed extern void ms_get_pos(int* x, int* y);

// Gets the screen size for the mouse.
managed extern void ms_get_screensize(int* w, int* h);

// Gets the sensitivity of the mouse.
managed extern float ms_get_sensitivity(void);

// Resets the scroll delta (COSMOS Gen2 parity).
managed extern void ms_reset_scroll(void);

// Sets the mouse position.
managed extern void ms_set_pos(int x, int y);

// Sets the screen size for the mouse.
managed extern void ms_set_screensize(int w, int h);

// Sets the sensitivity of the mouse.
managed extern void ms_set_sensitivity(float v);