class com.opencpi.util.LocaleText
{
   static var eventSource;
   static var locale;
   static var localeDataMC;
   static var dataArray;
   static var localeDirectoryURL;
   static var EVENT_LOAD_COMPLETED = "onLoadComplete";
   static var LANG_ID_LOADERROR = 0;
   static var LANG_ID_EN = 1;
   static var LANG_ID_PT = 2;
   static var LANG_ID_FR = 3;
   static var LANG_ID_ES = 4;
   static var LANG_ID_DE = 5;
   static var LANG_ID_RU = 6;
   static var LANG_ID_DEFAULT = com.opencpi.util.LocaleText.LANG_ID_EN;
   static var LANG_LOC_FILENAME = "locale";
   static var LANG_LOC_FILETYPE = ".swf";
   static var LANG_LOC_DIRECTORY = "lang";
   static var LANG_LOC_EN = "en";
   static var LANG_LOC_PT = "pt";
   static var LANG_LOC_FR = "fr";
   static var LANG_LOC_ES = "es";
   static var LANG_LOC_DE = "de";
   static var LANG_LOC_RU = "ru";
   static var localeVersion = undefined;
   static var localeID = 0;
   static var ready = false;
   function LocaleText()
   {
   }
   static function init($parent, $languageID, $movieLocation, $versionNumber, $useLoader)
   {
      com.opencpi.util.LocaleText.debugTrace("initialise locale text");
      com.opencpi.util.LocaleText.ready = false;
      if(com.opencpi.util.LocaleText.eventSource == undefined)
      {
         com.opencpi.util.LocaleText.eventSource = new Object();
         mx.events.EventDispatcher.initialize(com.opencpi.util.LocaleText.eventSource);
      }
      if($useLoader == undefined)
      {
         $useLoader = false;
      }
      if($languageID == undefined)
      {
         $languageID = com.opencpi.util.LocaleText.getLocaleID();
      }
      com.opencpi.util.LocaleText.localeID = $languageID;
      var _loc1_ = com.opencpi.util.LocaleText.getLocale(com.opencpi.util.LocaleText.localeID);
      com.opencpi.util.LocaleText.locale = com.opencpi.util.LocaleText.getLocale(com.opencpi.util.LocaleText.localeID);
      if($versionNumber == undefined)
      {
         if(com.opencpi.util.LocaleText.localeVersion == undefined)
         {
            _loc1_ = com.opencpi.util.LocaleText.LANG_LOC_DIRECTORY + "/" + _loc1_ + "/" + com.opencpi.util.LocaleText.LANG_LOC_FILENAME + com.opencpi.util.LocaleText.LANG_LOC_FILETYPE;
         }
         else
         {
            _loc1_ = com.opencpi.util.LocaleText.LANG_LOC_DIRECTORY + "/" + _loc1_ + "/" + com.opencpi.util.LocaleText.LANG_LOC_FILENAME + com.opencpi.util.LocaleText.localeVersion + com.opencpi.util.LocaleText.LANG_LOC_FILETYPE;
         }
      }
      else
      {
         _loc1_ = com.opencpi.util.LocaleText.LANG_LOC_DIRECTORY + "/" + _loc1_ + "/" + com.opencpi.util.LocaleText.LANG_LOC_FILENAME + $versionNumber + com.opencpi.util.LocaleText.LANG_LOC_FILETYPE;
      }
      com.opencpi.util.LocaleText.localeDataMC = $parent.createEmptyMovieClip("localeDataMC",$parent.getNextHighestDepth());
      var _loc2_ = new Object();
      var _loc3_ = new MovieClipLoader();
      if($languageID == com.opencpi.util.LocaleText.LANG_ID_LOADERROR)
      {
         _loc2_.onLoadError = function($targetMC, $errorMessage)
         {
            com.opencpi.util.LocaleText.debugTrace("load error: " + $errorMessage,com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
            com.opencpi.util.LocaleText.handleLoadComplete($targetMC);
         };
      }
      else
      {
         _loc2_.onLoadError = function($targetMC)
         {
            com.opencpi.util.LocaleText.init($targetMC,com.opencpi.util.LocaleText.LANG_ID_LOADERROR);
         };
      }
      if($movieLocation != undefined)
      {
         _loc1_ = $movieLocation + _loc1_;
      }
      if($useLoader)
      {
         _loc2_.onLoadProgress = function($targetMC, $loadProgress, $loadTotal)
         {
            com.opencpi.util.Loader.handleLoadProgress($targetMC,$loadProgress,$loadTotal);
         };
         _loc2_.onLoadInit = function($targetMC)
         {
            com.opencpi.util.LocaleText.handleLoadComplete($targetMC);
            com.opencpi.util.Loader.handleLoadComplete($targetMC);
         };
         com.opencpi.util.LocaleText.debugTrace("load filename " + _loc1_ + " using Loader class");
         _loc3_.addListener(_loc2_);
         _loc3_.loadClip(_loc1_,com.opencpi.util.LocaleText.localeDataMC);
         com.opencpi.util.Loader.addProgressObject(_loc3_.getProgress(com.opencpi.util.LocaleText.localeDataMC));
      }
      else
      {
         _loc2_.onLoadInit = function($targetMC)
         {
            com.opencpi.util.LocaleText.handleLoadComplete($targetMC);
         };
         com.opencpi.util.LocaleText.debugTrace("load filename " + _loc1_ + " standalone");
         _loc3_.addListener(_loc2_);
         _loc3_.loadClip(_loc1_,com.opencpi.util.LocaleText.localeDataMC);
      }
   }
   static function handleLoadComplete($data)
   {
      com.opencpi.util.LocaleText.debugTrace("locale text loaded OK!");
      com.opencpi.util.LocaleText.dataArray = new Array();
      for(var _loc2_ in $data.localeText)
      {
         com.opencpi.util.LocaleText.dataArray[$data.localeText[_loc2_].id] = $data.localeText[_loc2_].value;
         com.opencpi.util.LocaleText.debugTrace("dataArray[" + $data.localeText[_loc2_].id + "] = " + $data.localeText[_loc2_].value);
      }
      var _loc3_ = new Object();
      _loc3_.target = com.opencpi.util.LocaleText;
      _loc3_.type = com.opencpi.util.LocaleText.EVENT_LOAD_COMPLETED;
      com.opencpi.util.LocaleText.ready = true;
      com.opencpi.util.LocaleText.eventSource.dispatchEvent(_loc3_);
      com.opencpi.util.LocaleText.debugTrace("dispatched LOAD_COMPLETED event");
   }
   static function addEventListener($listener)
   {
      if(com.opencpi.util.LocaleText.eventSource == undefined)
      {
         com.opencpi.util.LocaleText.eventSource = new Object();
         mx.events.EventDispatcher.initialize(com.opencpi.util.LocaleText.eventSource);
      }
      com.opencpi.util.LocaleText.eventSource.addEventListener(com.opencpi.util.LocaleText.EVENT_LOAD_COMPLETED,$listener);
   }
   static function removeEventListener($listener)
   {
      com.opencpi.util.LocaleText.eventSource.removeEventListener(com.opencpi.util.Loader.EVENT_LOAD_COMPLETED,$listener);
   }
   static function getText($stringID)
   {
      if(!com.opencpi.util.LocaleText.ready)
      {
         com.opencpi.util.LocaleText.debugTrace("getText called when not ready",com.opencpi.util.Reporting.DEBUGLEVEL_WARNING);
         return "[id:" + $stringID + " not ready]";
      }
      if(com.opencpi.util.LocaleText.dataArray[$stringID] == undefined)
      {
         com.opencpi.util.LocaleText.debugTrace("load error for string: " + $stringID,com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
         return "[id:" + $stringID + " undefined]";
      }
      return com.opencpi.util.LocaleText.dataArray[$stringID];
   }
   static function localizeField($field, $stringID, $verticalAlign, $minFontSize)
   {
      $field.text = com.opencpi.util.LocaleText.getText($stringID);
      com.opencpi.text.TextResize.scaleDown($field,$verticalAlign,$minFontSize);
   }
   static function getTextReplaced($stringID, $replacements)
   {
      var _loc2_ = com.opencpi.util.LocaleText.getText($stringID);
      var _loc3_ = $replacements.length;
      var _loc1_ = 0;
      while(_loc1_ < _loc3_)
      {
         _loc2_ = _loc2_.split("%" + _loc1_).join($replacements[_loc1_]);
         _loc1_ += 1;
      }
      return _loc2_;
   }
   static function getLocale($localeID)
   {
      switch($localeID)
      {
         case com.opencpi.util.LocaleText.LANG_ID_EN:
            return com.opencpi.util.LocaleText.LANG_LOC_EN;
         case com.opencpi.util.LocaleText.LANG_ID_PT:
            return com.opencpi.util.LocaleText.LANG_LOC_PT;
         case com.opencpi.util.LocaleText.LANG_ID_FR:
            return com.opencpi.util.LocaleText.LANG_LOC_FR;
         case com.opencpi.util.LocaleText.LANG_ID_ES:
            return com.opencpi.util.LocaleText.LANG_LOC_ES;
         case com.opencpi.util.LocaleText.LANG_ID_DE:
            return com.opencpi.util.LocaleText.LANG_LOC_DE;
         case com.opencpi.util.LocaleText.LANG_ID_RU:
            return com.opencpi.util.LocaleText.LANG_LOC_RU;
         case com.opencpi.util.LocaleText.LANG_ID_LOADERROR:
            com.opencpi.util.LocaleText.debugTrace("load error occurred! reload using default language",com.opencpi.util.Reporting.DEBUGLEVEL_WARNING);
            return com.opencpi.util.LocaleText.LANG_LOC_EN;
         default:
            com.opencpi.util.LocaleText.debugTrace("unknown language id: " + $localeID + ", using default language instead",com.opencpi.util.Reporting.DEBUGLEVEL_WARNING);
            return com.opencpi.util.LocaleText.LANG_LOC_EN;
      }
   }
   static function setLocaleVersion($localeVersion)
   {
      com.opencpi.util.LocaleText.localeVersion = $localeVersion;
   }
   static function setLocaleID($localeID)
   {
      com.opencpi.util.LocaleText.localeID = $localeID;
   }
   static function getLocaleID()
   {
      return com.opencpi.util.LocaleText.localeID;
   }
   static function isReady()
   {
      return com.opencpi.util.LocaleText.ready;
   }
   static function attachLocaleClip($stringID, $target)
   {
      var _loc1_ = com.opencpi.util.LocaleText.localeDataMC.attachMovie($stringID,$stringID + "_mc",com.opencpi.util.LocaleText.localeDataMC.getNextHighestDepth());
      var _loc2_ = new flash.display.BitmapData(_loc1_._width,_loc1_._height,true,0);
      _loc2_.draw(_loc1_,new flash.geom.Matrix(),new flash.geom.ColorTransform(),"normal");
      $target.attachBitmap(_loc2_,$target.getNextHighestDepth());
      _loc1_.removeMovieClip();
   }
   static function getGameDirectory($url)
   {
      if($url == undefined)
      {
         if(com.opencpi.util.LocaleText.localeDirectoryURL == undefined)
         {
            com.opencpi.util.LocaleText.debugTrace("using cached locale directory url that hasn\'t been set yet!",com.opencpi.util.Reporting.DEBUGLEVEL_WARNING);
         }
         return com.opencpi.util.LocaleText.localeDirectoryURL;
      }
      var _loc3_ = $url.split("/");
      var _loc2_ = "";
      var _loc1_ = 0;
      while(_loc1_ < _loc3_.length - 1)
      {
         _loc2_ += _loc3_[_loc1_] + "/";
         _loc1_ += 1;
      }
      com.opencpi.util.LocaleText.localeDirectoryURL = _loc2_;
      return com.opencpi.util.LocaleText.localeDirectoryURL;
   }
   static function debugTrace($message, $priority)
   {
   }
}
