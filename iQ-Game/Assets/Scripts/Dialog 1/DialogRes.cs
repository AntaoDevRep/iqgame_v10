using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogRes 
{
    //Main Application: Dialog to ensure the Quit action
    public const int LEAVE_APP_DIALOG = 100;
    public const string LEAVE_APP_DIALOG_HEADLINE = "Hinweis";
    public const string LEAVE_APP_DIALOG_MESSAGE = "Sind Sie sicher die App verlassen zu wollen?";
    public const string LEAVE_APP_DIALOG_POSITIVE_BUTTON = "Ja";
    public const string LEAVE_APP_DIALOG_NEGATIVE_BUTTON = "Nein";

    //Main Menu Scene: Internet is unavailable dialog
    public const int NO_INTERNET_DIALOG = 200;
    public const string NO_INTERNET_DIALOG_HEADLINE = "Sie sind offline!";
    public const string NO_INTERNET_DIALOG_MESSAGE = "Der Studienserver ist nicht erreichbar. Möchten Sie im Offline-Modus spielen? Das bedeutet, dass die Spielergebnisse lokal auf dem Tablett gespeichert werden und später auf den Server übertragen werden könnten.";
    public const string NO_INTERNET_DIALOG_POSITIVE_BUTTON = "offline spielen";
    public const string NO_INTERNET_DIALOG_NEGATIVE_BUTTON = "erneut versuchen";

    public const int INVALID_PROBAND_DATA_DIALOG = 201;
    public const int PROBAND_DATA_NOT_FOUND = 202;
    public const int NOT_ABLE_TO_CREATE_NEW_PROBAND_BY_SERVER = 203;

    //Gait Analysis Scene
    public const int CLICK_START_BEFORE_ADD_MARK_DIALOG = 301;
    public const string CLICK_START_BEFORE_ADD_MARK_DIALOG_HEADLINE = "Fehleingabe";
    public const string CLICK_START_BEFORE_ADD_MARK_DIALOG_MESSAGE = "Bitte klicken Sie zunächst auf die Schaltfläche \"Start\".";
    public const string CLICK_START_BEFORE_ADD_MARK_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string CLICK_START_BEFORE_ADD_MARK_DIALOG_NEGATIVE_BUTTON = "";

    public const int GAIT_DATA_IS_SAVING_DIALOG = 3021;
    public const string GAIT_DATA_IS_SAVING_DIALOG_HEADLINE = "Info.";
    public const string GAIT_DATA_IS_SAVING_DIALOG_MESSAGE = "Die Messdaten werden gespeichert...";
    public const string GAIT_DATA_IS_SAVING_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string GAIT_DATA_IS_SAVING_DIALOG_NEGATIVE_BUTTON = "";

    public const int GAIT_DATA_SAVED_DIALOG = 302;
    public const string GAIT_DATA_SAVED_DIALOG_HEADLINE = "Info.";
    public const string GAIT_DATA_SAVED_DIALOG_MESSAGE = "Die Messdaten wurden erfolgreich gespeichert.";
    public const string GAIT_DATA_SAVED_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string GAIT_DATA_SAVED_DIALOG_NEGATIVE_BUTTON = "";

    public const int GAIT_DATA_SAVED_FAILED_DIALOG = 3022;
    public const string GAIT_DATA_SAVED_FAILED_DIALOG_HEADLINE = "Info.";
    public const string GAIT_DATA_SAVED_FAILED_DIALOG_MESSAGE = "Die Messdaten wurden nicht erfolgreich gespeichert.";
    public const string GAIT_DATA_SAVED_FAILED_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string GAIT_DATA_SAVED_FAILED_DIALOG_NEGATIVE_BUTTON = "";

    public const int GAIT_DATA_NOT_SAVED_DIALOG = 303;
    public const string GAIT_DATA_NOT_SAVED_DIALOG_HEADLINE = "Info.";
    public const string GAIT_DATA_NOT_SAVED_DIALOG_MESSAGE = "Die Messdaten können nicht gespeichert werden.";
    public const string GAIT_DATA_NOT_SAVED_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string GAIT_DATA_NOT_SAVED_DIALOG_NEGATIVE_BUTTON = "";

    public const int USE_RETRY_BY_REPEAT_DIALOG = 304;
    public const string USE_RETRY_BY_REPEAT_DIALOG_HEADLINE = "Info.";
    public const string USE_RETRY_BY_REPEAT_DIALOG_MESSAGE = "Bitte drücken Sie \"wiederholen\", um diesen Parcours neu zu starten.";
    public const string USE_RETRY_BY_REPEAT_DIALOG_POSITIVE_BUTTON = "Ok";
    public const string USE_RETRY_BY_REPEAT_DIALOG_NEGATIVE_BUTTON = "";

    public const int SAVE_DATA_BEFORE_LEAVE_DIALOG = 305;
    public const string SAVE_DATA_BEFORE_LEAVE_DIALOG_HEADLINE = "Info.";
    public const string SAVE_DATA_BEFORE_LEAVE_DIALOG_MESSAGE = "Die Messwerte wurden nicht gespeichert, möchten Sie sie vor dem weiteren Test speichern?";
    public const string SAVE_DATA_BEFORE_LEAVE_DIALOG_POSITIVE_BUTTON = "Ja";
    public const string SAVE_DATA_BEFORE_LEAVE_DIALOG_NEGATIVE_BUTTON = "Nein";


    //My Data Receiver: Dialog to show the interrupts of sole connection
    public const int SOLE_CONNECTION_STOPPED_DIALOG = 400;
    public const string SOLE_CONNECTION_STOPPED_HEADLINE = "Hinweis";
    public const string SOLE_CONNECTION_STOPPED_MESSAGE = "Die Verbindung zur Einlegesohle ist unterbrochen, bitte wechseln Sie zu \"Insole Manager App\", um die Verbindungen zu überprüfen.";
    public const string SOLE_CONNECTION_STOPPED_POSITIVE_BUTTON = "Ja";
    public const string SOLE_CONNECTION_STOPPED_NEGATIVE_BUTTON = "";
}
