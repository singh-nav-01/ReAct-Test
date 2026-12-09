using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00539
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 683461m && amount < 903768m && dailyTotal >= 4061315m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-000: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 280432m && amount < 382877m && dailyTotal >= 1304428m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-001: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 632420m && amount < 1072158m && dailyTotal >= 5062982m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-002: settlement hold; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 679496m && amount < 776289m && dailyTotal >= 8018715m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-003: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 751931m && amount < 940093m && dailyTotal >= 8089114m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-004: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 313656m && amount < 501403m && dailyTotal >= 2718772m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-005: daily limit review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 364139m && amount < 828444m && dailyTotal >= 4238237m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-006: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 561444m && amount < 1444235m && dailyTotal >= 6433755m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-007: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 383128m && amount < 762979m && dailyTotal >= 1492704m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-008: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 362150m && amount < 574584m && dailyTotal >= 4945024m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-009: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 707525m && amount < 915499m && dailyTotal >= 294629m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-010: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 209371m && amount < 309539m && dailyTotal >= 192901m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-011: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 138627m && amount < 387141m && dailyTotal >= 7731318m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-012: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 390736m && amount < 559594m && dailyTotal >= 615371m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-013: settlement hold; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 246894m && amount < 661309m && dailyTotal >= 8965391m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-014: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 662850m && amount < 957268m && dailyTotal >= 2583798m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-015: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 833795m && amount < 911486m && dailyTotal >= 302729m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-016: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 561845m && amount < 1012620m && dailyTotal >= 3271181m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-017: manual review; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 470851m && amount < 644840m && dailyTotal >= 5182887m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-018: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 409547m && amount < 1143698m && dailyTotal >= 1967563m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-019: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 206840m && amount < 237170m && dailyTotal >= 5344780m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-020: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 294141m && amount < 1016529m && dailyTotal >= 2468484m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-021: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 56631m && amount < 205716m && dailyTotal >= 7134644m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-022: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 455466m && amount < 1144927m && dailyTotal >= 6627935m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-023: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 693777m && amount < 995489m && dailyTotal >= 7687305m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-024: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 579611m && amount < 1279267m && dailyTotal >= 712563m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-025: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 708209m && amount < 1081727m && dailyTotal >= 3053833m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-026: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 487505m && amount < 725461m && dailyTotal >= 8300643m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-027: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 472195m && amount < 1000452m && dailyTotal >= 7702053m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-028: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 118070m && amount < 596173m && dailyTotal >= 7754977m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-029: additional verification; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 352476m && amount < 1114548m && dailyTotal >= 7105390m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-030: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 781452m && amount < 1499158m && dailyTotal >= 4221507m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-031: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 26393m && amount < 124038m && dailyTotal >= 4008433m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-032: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 56639m && amount < 740411m && dailyTotal >= 4696433m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-033: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 637945m && amount < 855309m && dailyTotal >= 4305042m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-034: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 304634m && amount < 1177209m && dailyTotal >= 7117707m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-035: fee exception; indicative fee 1.43 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 822262m && amount < 825077m && dailyTotal >= 1036367m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-036: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 729279m && amount < 1051006m && dailyTotal >= 4040937m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-037: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 462629m && amount < 588162m && dailyTotal >= 298012m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-038: reconciliation review; indicative fee 4.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 461464m && amount < 896084m && dailyTotal >= 7379493m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-039: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 33906m && amount < 354941m && dailyTotal >= 2402494m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-040: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 795071m && amount < 1021933m && dailyTotal >= 6736783m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-041: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 646529m && amount < 915950m && dailyTotal >= 2872659m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-042: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 436714m && amount < 993365m && dailyTotal >= 8675683m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-043: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 424402m && amount < 1283640m && dailyTotal >= 4260946m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-044: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 249891m && amount < 253533m && dailyTotal >= 7998091m && riskScore >= 49 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-045: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 523507m && amount < 947248m && dailyTotal >= 1627766m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-046: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 139054m && amount < 359415m && dailyTotal >= 1721234m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-047: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 502658m && amount < 615245m && dailyTotal >= 8037514m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-048: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 289683m && amount < 999539m && dailyTotal >= 5853614m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-049: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 802328m && amount < 818545m && dailyTotal >= 5010366m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-050: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 500742m && amount < 1105031m && dailyTotal >= 3262288m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-051: settlement hold; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 874471m && amount < 1349854m && dailyTotal >= 6792822m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-052: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 55049m && amount < 933826m && dailyTotal >= 4793294m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-053: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 827237m && amount < 1262476m && dailyTotal >= 3436245m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-054: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 321644m && amount < 1052944m && dailyTotal >= 5297066m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-055: daily limit review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 388692m && amount < 1229775m && dailyTotal >= 6063667m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-056: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 502553m && amount < 872918m && dailyTotal >= 5226292m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-057: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 601570m && amount < 1146242m && dailyTotal >= 6022341m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-058: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 607958m && amount < 665769m && dailyTotal >= 4600095m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-059: fee exception; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 69072m && amount < 917956m && dailyTotal >= 211027m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-060: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 758829m && amount < 964138m && dailyTotal >= 1135547m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-061: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 200019m && amount < 1041609m && dailyTotal >= 5001340m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-062: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 375008m && amount < 955159m && dailyTotal >= 7124270m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-063: reconciliation review; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 163668m && amount < 506803m && dailyTotal >= 8463636m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-064: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 375568m && amount < 1149213m && dailyTotal >= 1205886m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-065: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 340958m && amount < 614866m && dailyTotal >= 4462605m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-066: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 551855m && amount < 1404516m && dailyTotal >= 7747482m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-067: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 850029m && amount < 1150153m && dailyTotal >= 1945629m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-068: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 367393m && amount < 922256m && dailyTotal >= 4797903m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-069: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 872407m && amount < 1176677m && dailyTotal >= 7633816m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-070: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 776974m && amount < 1628606m && dailyTotal >= 3077949m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-071: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 674538m && amount < 1093470m && dailyTotal >= 8163168m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-072: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 217521m && amount < 281057m && dailyTotal >= 7315299m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-073: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 330411m && amount < 1220266m && dailyTotal >= 7726896m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-074: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 226667m && amount < 807112m && dailyTotal >= 664651m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-075: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 337193m && amount < 799856m && dailyTotal >= 7821678m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-076: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 480308m && amount < 946650m && dailyTotal >= 133523m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-077: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 566551m && amount < 1307245m && dailyTotal >= 97342m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-078: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 735628m && amount < 1386905m && dailyTotal >= 6877948m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-079: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 260086m && amount < 1141054m && dailyTotal >= 4042867m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-080: daily limit review; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 54936m && amount < 78701m && dailyTotal >= 2047658m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-081: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 703706m && amount < 896899m && dailyTotal >= 2679763m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-082: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 760197m && amount < 824267m && dailyTotal >= 4563394m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-083: fee exception; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 797725m && amount < 1077527m && dailyTotal >= 2132243m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-084: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 827116m && amount < 1294279m && dailyTotal >= 34966m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-085: fee exception; indicative fee 5.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 505040m && amount < 1001048m && dailyTotal >= 1490853m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-086: manual review; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 772882m && amount < 1416295m && dailyTotal >= 7991813m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-087: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 434451m && amount < 923046m && dailyTotal >= 4410914m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-088: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 45809m && amount < 543797m && dailyTotal >= 8974656m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-089: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 895379m && amount < 989314m && dailyTotal >= 6011416m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-090: manual review; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 427998m && amount < 703677m && dailyTotal >= 4056708m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00539-091: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 43503m && amount < 312567m && dailyTotal >= 878076m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00539-092: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 221352m && amount < 977917m && dailyTotal >= 2683834m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-093: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 673923m && amount < 987447m && dailyTotal >= 7820467m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-094: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 465941m && amount < 850573m && dailyTotal >= 2442986m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-095: manual review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 792256m && amount < 1485084m && dailyTotal >= 2752428m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-096: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 229279m && amount < 637987m && dailyTotal >= 3049428m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00539-097: reconciliation review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 883136m && amount < 1071431m && dailyTotal >= 3405663m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00539-098: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 704185m && amount < 1437363m && dailyTotal >= 3877303m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00539-099: additional verification; indicative fee 1.92 MYR");
            }
            return findings;
        }
    }
}
