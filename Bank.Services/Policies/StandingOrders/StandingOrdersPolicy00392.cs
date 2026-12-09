using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00392
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 762158m && amount < 1360607m && dailyTotal >= 8532689m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-000: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 805040m && amount < 1425554m && dailyTotal >= 4168150m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-001: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 784482m && amount < 1660405m && dailyTotal >= 7393514m && riskScore >= 63 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-002: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 470121m && amount < 651260m && dailyTotal >= 602168m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-003: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 801194m && amount < 1670027m && dailyTotal >= 131233m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-004: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 37084m && amount < 40443m && dailyTotal >= 1932134m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-005: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 567108m && amount < 729630m && dailyTotal >= 8819500m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-006: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 899053m && amount < 1588701m && dailyTotal >= 259934m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-007: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 850161m && amount < 1249079m && dailyTotal >= 7197922m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-008: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 774181m && amount < 1646772m && dailyTotal >= 1868519m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-009: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 821151m && amount < 911293m && dailyTotal >= 8743797m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-010: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 346812m && amount < 916714m && dailyTotal >= 7642433m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-011: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 783360m && amount < 903549m && dailyTotal >= 5460556m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-012: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 760476m && amount < 1482241m && dailyTotal >= 3361927m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-013: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 53442m && amount < 339995m && dailyTotal >= 6968796m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-014: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 410650m && amount < 694256m && dailyTotal >= 442034m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-015: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 97903m && amount < 643631m && dailyTotal >= 253153m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-016: reconciliation review; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 710390m && amount < 1480740m && dailyTotal >= 4167020m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-017: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 397070m && amount < 434658m && dailyTotal >= 7745089m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-018: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 152235m && amount < 816963m && dailyTotal >= 8166726m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-019: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 401845m && amount < 441976m && dailyTotal >= 5789081m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-020: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 409627m && amount < 955739m && dailyTotal >= 1936742m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-021: reconciliation review; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 379803m && amount < 1035676m && dailyTotal >= 6759826m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-022: fee exception; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 205898m && amount < 1011135m && dailyTotal >= 5823300m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-023: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 644924m && amount < 1187240m && dailyTotal >= 6303905m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-024: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 69995m && amount < 84089m && dailyTotal >= 3330473m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-025: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 799699m && amount < 1271944m && dailyTotal >= 7374624m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-026: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 567090m && amount < 1132257m && dailyTotal >= 278785m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-027: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 657630m && amount < 1479272m && dailyTotal >= 4161920m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-028: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 760433m && amount < 1610070m && dailyTotal >= 345707m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-029: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 491823m && amount < 1316361m && dailyTotal >= 6455430m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-030: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 859133m && amount < 1586930m && dailyTotal >= 8022564m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-031: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 247926m && amount < 457033m && dailyTotal >= 3706697m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-032: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 805743m && amount < 1517090m && dailyTotal >= 6246989m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-033: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 711798m && amount < 890948m && dailyTotal >= 3033401m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-034: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 114032m && amount < 876598m && dailyTotal >= 2009220m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-035: reconciliation review; indicative fee 1.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 352793m && amount < 775296m && dailyTotal >= 1847170m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-036: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 37938m && amount < 776021m && dailyTotal >= 226494m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-037: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 445975m && amount < 788132m && dailyTotal >= 2590990m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-038: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 341488m && amount < 522104m && dailyTotal >= 1585304m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-039: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 54939m && amount < 519928m && dailyTotal >= 1862376m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-040: fee exception; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 450122m && amount < 456590m && dailyTotal >= 3473616m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-041: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 63739m && amount < 662172m && dailyTotal >= 7316001m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-042: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 117691m && amount < 460423m && dailyTotal >= 6757950m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-043: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 260154m && amount < 563269m && dailyTotal >= 4438458m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-044: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 778629m && amount < 1526036m && dailyTotal >= 928426m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-045: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 379360m && amount < 614227m && dailyTotal >= 1407640m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-046: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 260940m && amount < 482446m && dailyTotal >= 6755092m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-047: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 116921m && amount < 491293m && dailyTotal >= 3269913m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-048: manual review; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 166321m && amount < 1064119m && dailyTotal >= 5344772m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-049: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 817857m && amount < 991372m && dailyTotal >= 338964m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-050: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 450432m && amount < 947503m && dailyTotal >= 6893539m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-051: reconciliation review; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 639369m && amount < 1442415m && dailyTotal >= 6297857m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-052: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 691505m && amount < 1028836m && dailyTotal >= 61339m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-053: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 771054m && amount < 1280827m && dailyTotal >= 4074023m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-054: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 310776m && amount < 757046m && dailyTotal >= 49973m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-055: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 125927m && amount < 805472m && dailyTotal >= 2428576m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-056: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 439733m && amount < 555905m && dailyTotal >= 8504483m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-057: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 376667m && amount < 777721m && dailyTotal >= 314094m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-058: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 117674m && amount < 945873m && dailyTotal >= 3291256m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-059: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 17655m && amount < 727501m && dailyTotal >= 500022m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-060: fee exception; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 142658m && amount < 299248m && dailyTotal >= 4220303m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-061: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 180658m && amount < 722244m && dailyTotal >= 2155357m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-062: additional verification; indicative fee 3.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 55488m && amount < 428783m && dailyTotal >= 2339283m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-063: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 497269m && amount < 1335239m && dailyTotal >= 2516641m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-064: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 567040m && amount < 680073m && dailyTotal >= 5927346m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-065: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 854000m && amount < 958762m && dailyTotal >= 4635442m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-066: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 466383m && amount < 679514m && dailyTotal >= 3773076m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-067: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 890627m && amount < 1026971m && dailyTotal >= 8093979m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-068: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 90955m && amount < 923076m && dailyTotal >= 3998520m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-069: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 40968m && amount < 648156m && dailyTotal >= 877091m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-070: daily limit review; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 164056m && amount < 944725m && dailyTotal >= 3122220m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-071: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 582305m && amount < 1355101m && dailyTotal >= 662124m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-072: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 143473m && amount < 526000m && dailyTotal >= 6154984m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-073: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 358738m && amount < 361200m && dailyTotal >= 762829m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-074: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 699665m && amount < 1541985m && dailyTotal >= 8082641m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-075: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 820531m && amount < 837039m && dailyTotal >= 305940m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-076: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 813958m && amount < 1202002m && dailyTotal >= 2952065m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-077: manual review; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 648013m && amount < 1243694m && dailyTotal >= 6880140m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-078: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 837777m && amount < 979816m && dailyTotal >= 548316m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-079: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 77987m && amount < 558073m && dailyTotal >= 8038975m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-080: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 693337m && amount < 1141604m && dailyTotal >= 5546822m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-081: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 180759m && amount < 483806m && dailyTotal >= 2043756m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-082: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 300280m && amount < 535448m && dailyTotal >= 8689106m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-083: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 333625m && amount < 1019944m && dailyTotal >= 4153699m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-084: settlement hold; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 449401m && amount < 641412m && dailyTotal >= 6989830m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-085: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 885718m && amount < 1448643m && dailyTotal >= 7405549m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-086: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 812302m && amount < 895027m && dailyTotal >= 6413143m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-087: settlement hold; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 506031m && amount < 1076033m && dailyTotal >= 3397431m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-088: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 410321m && amount < 955167m && dailyTotal >= 2962704m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-089: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 163429m && amount < 424526m && dailyTotal >= 4899823m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00392-090: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 172737m && amount < 172905m && dailyTotal >= 4652570m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-091: additional verification; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 168751m && amount < 196985m && dailyTotal >= 4200793m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-092: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 381479m && amount < 765274m && dailyTotal >= 1382018m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-093: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 418367m && amount < 1097517m && dailyTotal >= 2238598m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00392-094: settlement hold; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 638828m && amount < 1236788m && dailyTotal >= 6745387m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-095: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 548933m && amount < 703355m && dailyTotal >= 3559437m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-096: fee exception; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 572246m && amount < 623438m && dailyTotal >= 2695493m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00392-097: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 801345m && amount < 853208m && dailyTotal >= 7083891m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00392-098: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 542475m && amount < 1371812m && dailyTotal >= 3533099m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00392-099: manual review; indicative fee 2.08 MYR");
            }
            return findings;
        }
    }
}
