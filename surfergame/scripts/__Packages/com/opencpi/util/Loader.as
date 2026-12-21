class com.opencpi.util.Loader
{
   static var eventSource;
   static var EVENT_LOAD_COMPLETED = "onLoadComplete";
   static var EVENT_LOAD_IN_PROGRESS = "onLoadProgress";
   static var loadedMovies = 0;
   static var submovieProgress = new Array();
   static var localeVersion = undefined;
   static var localeOverride = undefined;
   function Loader()
   {
   }
   static function loadAllMovies($parent, $movieLocations, $initLocaleText)
   {
      if(com.opencpi.util.Loader.eventSource == undefined)
      {
         com.opencpi.util.Loader.eventSource = new Object();
         mx.events.EventDispatcher.initialize(com.opencpi.util.Loader.eventSource);
      }
      com.opencpi.util.Loader.submovieProgress = new Array();
      com.opencpi.util.Loader.loadedMovies = 0;
      if($initLocaleText == undefined)
      {
         $initLocaleText = true;
      }
      var _loc3_;
      var _loc2_;
      var _loc1_;
      var _loc6_;
      var _loc7_;
      if($movieLocations == undefined)
      {
         com.opencpi.util.Loader.debugTrace("no movieLocations array given!",com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
      }
      else
      {
         _loc3_ = $movieLocations[0].split("/");
         _loc2_ = "";
         _loc1_ = 0;
         while(_loc1_ < _loc3_.length - 1)
         {
            _loc2_ += _loc3_[_loc1_] + "/";
            _loc1_ += 1;
         }
         com.opencpi.util.Loader.debugTrace("root directory is \'" + _loc2_ + "\'");
         _loc6_ = com.opencpi.util.Loader.localeOverride == undefined ? com.opencpi.util.LocaleText.LANG_ID_EN : com.opencpi.util.Loader.localeOverride;
         _loc7_ = com.opencpi.util.Loader.localeVersion == undefined ? com.opencpi.util.Loader.localeVersion : com.opencpi.util.Loader.localeVersion;
         if($initLocaleText)
         {
            com.opencpi.util.LocaleText.init($parent,_loc6_,_loc2_,_loc7_,true);
         }
      }
      _loc1_ = 0;
      while(_loc1_ < $movieLocations.length)
      {
         com.opencpi.util.Loader.loadSubmovie($parent,$movieLocations[_loc1_],_loc1_);
         _loc1_ += 1;
      }
   }
   static function loadSubmovie($parent, $movieLocation, $movieNum)
   {
      com.opencpi.util.Loader.debugTrace("load submovie");
      if($parent == undefined)
      {
         com.opencpi.util.Loader.debugTrace("cannot load movie, parent movie is undefined!",com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
         return undefined;
      }
      if($movieLocation == undefined)
      {
         com.opencpi.util.Loader.debugTrace("cannot load movie, movie location is undefined!",com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
         return undefined;
      }
      var _loc3_ = $parent.createEmptyMovieClip("loadDataMC" + $movieNum,$parent.getNextHighestDepth());
      var _loc1_ = new Object();
      var _loc2_ = new MovieClipLoader();
      _loc1_.onLoadInit = function($targetMC)
      {
         com.opencpi.util.Loader.handleLoadComplete($targetMC);
      };
      _loc1_.onLoadProgress = function($targetMC, $loadProgress, $loadTotal)
      {
         com.opencpi.util.Loader.handleLoadProgress($targetMC,$loadProgress,$loadTotal);
      };
      _loc1_.onLoadError = function($targetMC, $errorMessage)
      {
         com.opencpi.util.Loader.debugTrace("error loading submovie: " + $errorMessage,com.opencpi.util.Reporting.DEBUGLEVEL_ERROR);
      };
      _loc2_.addListener(_loc1_);
      _loc2_.loadClip($movieLocation,_loc3_);
      com.opencpi.util.Loader.addProgressObject(_loc2_.getProgress(_loc3_));
   }
   static function handleLoadProgress($mainMovie, $loadProgress, $loadTotal)
   {
      var _loc2_ = 0;
      var _loc3_ = 0;
      var _loc1_ = 0;
      while(_loc1_ < com.opencpi.util.Loader.submovieProgress.length)
      {
         if(com.opencpi.util.Loader.submovieProgress[_loc1_].movieClip == $mainMovie)
         {
            com.opencpi.util.Loader.submovieProgress[_loc1_].bytesLoaded = $loadProgress;
            com.opencpi.util.Loader.submovieProgress[_loc1_].bytesTotal = $loadTotal;
         }
         _loc3_ += com.opencpi.util.Loader.submovieProgress[_loc1_].bytesLoaded;
         _loc2_ += com.opencpi.util.Loader.submovieProgress[_loc1_].bytesTotal;
         _loc1_ += 1;
      }
      var _loc7_ = _loc3_ / _loc2_ * 100;
      com.opencpi.util.Loader.debugTrace("updated load progress. movie is now " + Math.round(_loc7_) + "% loaded");
   }
   static function handleLoadComplete($mainMovie)
   {
      com.opencpi.util.Loader.debugTrace("submovie loaded OK! are all loaded?");
      if($mainMovie._name != "loadDataMC0")
      {
         $mainMovie.removeMovieClip();
      }
      com.opencpi.util.Loader.loadedMovies += 1;
      var _loc1_;
      if(com.opencpi.util.Loader.loadedMovies >= com.opencpi.util.Loader.submovieProgress.length)
      {
         com.opencpi.util.Loader.debugTrace("all movies loaded OK!");
         _loc1_ = new Object();
         _loc1_.target = com.opencpi.util.Loader;
         _loc1_.type = com.opencpi.util.Loader.EVENT_LOAD_COMPLETED;
         com.opencpi.util.Loader.eventSource.dispatchEvent(_loc1_);
         com.opencpi.util.Loader.debugTrace("dispatched LOAD_COMPLETED event");
      }
   }
   static function addEventListener($listener)
   {
      if(com.opencpi.util.Loader.eventSource == undefined)
      {
         com.opencpi.util.Loader.eventSource = new Object();
         mx.events.EventDispatcher.initialize(com.opencpi.util.Loader.eventSource);
      }
      com.opencpi.util.Loader.eventSource.addEventListener(com.opencpi.util.Loader.EVENT_LOAD_COMPLETED,$listener);
   }
   static function removeEventListener($listener)
   {
      com.opencpi.util.Loader.eventSource.removeEventListener(com.opencpi.util.Loader.EVENT_LOAD_COMPLETED,$listener);
   }
   static function setLocale($locale)
   {
      com.opencpi.util.Loader.localeOverride = $locale;
   }
   static function setLocaleVersion($localeVersion)
   {
      com.opencpi.util.Loader.localeVersion = $localeVersion;
   }
   static function addProgressObject($progress)
   {
      com.opencpi.util.Loader.submovieProgress.push($progress);
   }
   static function debugTrace($message, $priority)
   {
      if($priority == undefined)
      {
         $priority = com.opencpi.util.Reporting.DEBUGLEVEL_MESSAGE;
      }
      if(com.opencpi.util.Reporting.DEBUG_LOCALE)
      {
         com.opencpi.util.Reporting.debugTrace("(Loader) " + $message,$priority);
      }
   }
}
