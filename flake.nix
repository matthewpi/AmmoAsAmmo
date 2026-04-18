{
  description = "CSSharp Dev Environment";

  inputs = {
    flake-parts = {
      url = "github:hercules-ci/flake-parts";
      inputs.nixpkgs-lib.follows = "nixpkgs";
    };

    # TODO: revert to `ithub:NixOS/nixpkgs/nixos-unstable` once
    # https://github.com/NixOS/nixpkgs/pull/506470 hits `nixos-unstable`.
    # That PR was already merged but is only on `master`.
    nixpkgs.url = "github:NixOS/nixpkgs/ea9e2ac4b2dff159dbcbea73fdc85179acd5797e";

    treefmt-nix = {
      url = "github:numtide/treefmt-nix";
      inputs.nixpkgs.follows = "nixpkgs";
    };
  };

  outputs = inputs:
    inputs.flake-parts.lib.mkFlake {inherit inputs;} {
      systems = inputs.nixpkgs.lib.systems.flakeExposed;

      imports = [inputs.treefmt-nix.flakeModule];

      # Per-system attributes.
      #
      # This generates `name`.${system} attrsets in a convinent way.
      perSystem = {
        pkgs,
        system,
        ...
      }: {
        _module.args.pkgs = import inputs.nixpkgs {inherit system;};

        # Configure the default devShell with common development dependencies.
        devShells.default = pkgs.mkShellNoCC (let
          # dotnetPackages = pkgs.dotnetCorePackages.dotnet_10;
          dotnetSdk = pkgs.dotnetCorePackages.sdk_10_0;
        in {
          packages = [
            dotnetSdk
            # dotnetPackages.aspnetcore
            # dotnetPackages.runtime
            # dotnetPackages.sdk

            pkgs.roslyn
            pkgs.roslyn-ls
            pkgs.omnisharp-roslyn
          ];
          env.DOTNET_ROOT = "${dotnetSdk}/share/dotnet/";
        });

        # treefmt configuration, used to format the entire repository tree.
        #
        # treefmt is called when `nix fmt` is ran.
        treefmt = {
          projectRootFile = "flake.nix";

          settings.global.excludes = [
            ".editorconfig"
            "LICENSE"
          ];

          programs = {
            # Enable alejandra, a Nix formatter.
            alejandra.enable = true;

            # Enable deadnix, a Nix linter/formatter that removes unused Nix code.
            deadnix.enable = true;
          };
        };
      };
    };
}
