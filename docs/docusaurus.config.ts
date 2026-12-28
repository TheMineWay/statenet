import { themes as prismThemes } from "prism-react-renderer";
import type { Config } from "@docusaurus/types";
import type * as Preset from "@docusaurus/preset-classic";

const config: Config = {
  title: "StateNet",
  tagline: "A lightweight .NET library for building strongly typed state machines.",
  favicon: "favicon.ico",

  // Set the production url of your site here
  url: "https://themineway.github.io",
  // Set the /<baseUrl>/ pathname under which your site is served
  // For GitHub pages deployment, it is often '/<projectName>/'
  baseUrl: "/statenet/",

  // GitHub pages deployment config.
  // If you aren't using GitHub pages, you don't need these.
  organizationName: "TheMineWay", // Usually your GitHub org/user name.
  projectName: "StateNet", // Usually your repo name.

  onBrokenLinks: "throw",

  // Even if you don't use internationalization, you can use this field to set
  // useful metadata like html lang. For example, if your site is Chinese, you
  // may want to replace "en" with "zh-Hans".
  i18n: {
    defaultLocale: "en",
    locales: ["en"],
  },

  presets: [
    [
      "classic",
      {
        docs: {
          sidebarPath: "./sidebars.ts",
          // Please change this to your repo.
          // Remove this to remove the "edit this page" links.
          editUrl: "https://github.com/TheMineWay/statenet/tree/main/docs",
        },
        theme: {
          customCss: "./src/css/custom.css",
        },
      } satisfies Preset.Options,
    ],
  ],

  themeConfig: {
    image: "img/logo.png",
    navbar: {
      title: "StateNet",
      logo: {
        alt: "StateNet logo",
        src: "logo.png",
      },
      items: [
        {
          type: "docSidebar",
          sidebarId: "tutorialSidebar",
          position: "left",
          label: "Tutorial",
        },
        { to: "blog", label: "Blog", position: "left" },
        {
          href: "https://github.com/TheMineWay/statenet",
          label: "GitHub",
          position: "right",
        },
      ],
    },
    footer: {
      style: "dark",
      links: [
        {
          title: "Docs",
          items: [
            {
              label: "Tutorial",
              to: "/docs/intro",
            },
            {
              label: "Blog",
              to: "/blog",
            },
          ],
        },
        {
          title: "More",
          items: [
            {
              label: "GitHub",
              href: "https://github.com/TheMineWay/statenet",
            },
          ],
        },
      ],
      copyright: `TheMineWay ${new Date().getFullYear()}, StateNet docs, Built with Docusaurus.`,
    },
    prism: {
      theme: prismThemes.github,
      darkTheme: prismThemes.dracula,
      additionalLanguages: ["csharp", "powershell"],
    },
    metadata: [
      {
        name: "description",
        content:
          "StateNet is a lightweight .NET library for building strongly typed finite state machines with actions, transitions, conditions, and events.",
      },
      {
        property: "og:description",
        content:
          "StateNet is a lightweight .NET library for building strongly typed finite state machines with actions, transitions, conditions, and events.",
      },
      {
        name: "twitter:description",
        content:
          "StateNet is a lightweight .NET library for building strongly typed finite state machines with actions, transitions, conditions, and events.",
      },
      {
        name: "keywords",
        content:
          "StateNet, finite state machine, state machine library, .NET, C#, NuGet",
      },
      { name: "twitter:card", content: "summary_large_image" },
    ],
    colorMode: {
      disableSwitch: false,
    }
  } satisfies Preset.ThemeConfig,
  markdown: {
    mermaid: true,
  },
  themes: ["@docusaurus/theme-mermaid"],
};

export default config;
