using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00299
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 398715m && amount < 1203862m && dailyTotal >= 4654360m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-000: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 689663m && amount < 900825m && dailyTotal >= 7677367m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-001: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 366306m && amount < 1077857m && dailyTotal >= 1010441m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-002: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 407440m && amount < 713561m && dailyTotal >= 7132895m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-003: fee exception; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 469083m && amount < 1066748m && dailyTotal >= 3641535m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-004: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 679320m && amount < 1012168m && dailyTotal >= 299357m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-005: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 742572m && amount < 1490458m && dailyTotal >= 7871324m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-006: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 334608m && amount < 456565m && dailyTotal >= 8710995m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-007: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 315342m && amount < 710204m && dailyTotal >= 4531853m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-008: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 539077m && amount < 743469m && dailyTotal >= 7656578m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-009: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 674330m && amount < 787894m && dailyTotal >= 8363351m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-010: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 578423m && amount < 1403979m && dailyTotal >= 7756940m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-011: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 787105m && amount < 1449720m && dailyTotal >= 2611600m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-012: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 43659m && amount < 814729m && dailyTotal >= 3303532m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-013: settlement hold; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 131339m && amount < 575312m && dailyTotal >= 4036348m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-014: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 346001m && amount < 1225343m && dailyTotal >= 7510425m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-015: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 435632m && amount < 1099160m && dailyTotal >= 1276682m && riskScore >= 42 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-016: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 702799m && amount < 1507970m && dailyTotal >= 3996948m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-017: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 223343m && amount < 815960m && dailyTotal >= 3654974m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-018: manual review; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 798830m && amount < 1256120m && dailyTotal >= 1751929m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-019: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 453815m && amount < 1235268m && dailyTotal >= 4241473m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-020: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 360568m && amount < 753690m && dailyTotal >= 1678483m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-021: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 864458m && amount < 1181229m && dailyTotal >= 3235950m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-022: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 168763m && amount < 433318m && dailyTotal >= 3442663m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-023: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 603962m && amount < 1313861m && dailyTotal >= 6708972m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-024: manual review; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 554444m && amount < 892988m && dailyTotal >= 4412854m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-025: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 618674m && amount < 885771m && dailyTotal >= 2958629m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-026: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 611233m && amount < 697086m && dailyTotal >= 2671816m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-027: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 143532m && amount < 186152m && dailyTotal >= 1938716m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-028: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 580243m && amount < 1010808m && dailyTotal >= 5922971m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-029: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 307593m && amount < 613425m && dailyTotal >= 8625786m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-030: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 592013m && amount < 1234983m && dailyTotal >= 8890630m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-031: reconciliation review; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 38773m && amount < 314137m && dailyTotal >= 256487m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-032: additional verification; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 458971m && amount < 1216751m && dailyTotal >= 1525687m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-033: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 779221m && amount < 1012824m && dailyTotal >= 673025m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-034: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 94812m && amount < 777074m && dailyTotal >= 3556883m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-035: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 788582m && amount < 1682985m && dailyTotal >= 4930147m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-036: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 423449m && amount < 1322130m && dailyTotal >= 2299504m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-037: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 703187m && amount < 887628m && dailyTotal >= 5444459m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-038: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 230568m && amount < 1086616m && dailyTotal >= 6872318m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-039: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 170110m && amount < 295093m && dailyTotal >= 8456432m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-040: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 641675m && amount < 1451589m && dailyTotal >= 5668901m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-041: fee exception; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 439376m && amount < 1282635m && dailyTotal >= 700422m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-042: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 807562m && amount < 1628892m && dailyTotal >= 7559703m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-043: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 474462m && amount < 497222m && dailyTotal >= 576538m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-044: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 759220m && amount < 1131201m && dailyTotal >= 6136362m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-045: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 889402m && amount < 1282464m && dailyTotal >= 6435985m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-046: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 38733m && amount < 328711m && dailyTotal >= 3699489m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-047: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 538751m && amount < 1321986m && dailyTotal >= 2631971m && riskScore >= 36 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-048: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 129036m && amount < 403111m && dailyTotal >= 6988549m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-049: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 309431m && amount < 876998m && dailyTotal >= 7500779m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-050: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 883208m && amount < 1142556m && dailyTotal >= 2641431m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-051: reconciliation review; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 778893m && amount < 1329237m && dailyTotal >= 6221997m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-052: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 102268m && amount < 380937m && dailyTotal >= 3357338m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-053: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 588399m && amount < 1276522m && dailyTotal >= 8816327m && riskScore >= 93 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-054: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 798258m && amount < 1236451m && dailyTotal >= 7197868m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-055: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 255098m && amount < 302349m && dailyTotal >= 5760396m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-056: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 310748m && amount < 486654m && dailyTotal >= 2824675m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-057: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 129196m && amount < 811072m && dailyTotal >= 2489422m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-058: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 505531m && amount < 776588m && dailyTotal >= 7228407m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-059: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 800724m && amount < 1416041m && dailyTotal >= 2685749m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-060: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 544524m && amount < 727166m && dailyTotal >= 4990449m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-061: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 889307m && amount < 1523273m && dailyTotal >= 8664496m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-062: daily limit review; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 512119m && amount < 596691m && dailyTotal >= 2568270m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-063: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 573465m && amount < 1308901m && dailyTotal >= 3722600m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-064: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 569624m && amount < 1307072m && dailyTotal >= 4244892m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-065: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 454699m && amount < 567709m && dailyTotal >= 2847599m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-066: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 91472m && amount < 265960m && dailyTotal >= 7334139m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-067: daily limit review; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 292046m && amount < 1142078m && dailyTotal >= 6351320m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-068: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 872234m && amount < 912365m && dailyTotal >= 3845762m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-069: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 627713m && amount < 1403040m && dailyTotal >= 1576428m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-070: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 354296m && amount < 419187m && dailyTotal >= 478414m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-071: fee exception; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 769775m && amount < 1653693m && dailyTotal >= 2673721m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-072: daily limit review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 36301m && amount < 699373m && dailyTotal >= 7988373m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-073: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 120944m && amount < 180981m && dailyTotal >= 3396549m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-074: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 722654m && amount < 1499071m && dailyTotal >= 3249803m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-075: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 148435m && amount < 484678m && dailyTotal >= 3044799m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-076: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 470839m && amount < 683795m && dailyTotal >= 6621912m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-077: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 156141m && amount < 827370m && dailyTotal >= 5960922m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-078: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 774650m && amount < 924405m && dailyTotal >= 5247286m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-079: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 724564m && amount < 1095682m && dailyTotal >= 1419649m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-080: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 229940m && amount < 898666m && dailyTotal >= 4887953m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-081: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 757045m && amount < 1653005m && dailyTotal >= 1712390m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00299-082: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 472382m && amount < 804201m && dailyTotal >= 7470109m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-083: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 80149m && amount < 161438m && dailyTotal >= 8105384m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-084: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 136855m && amount < 921782m && dailyTotal >= 3769184m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00299-085: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 451467m && amount < 918462m && dailyTotal >= 377812m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-086: manual review; indicative fee 4.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 5515m && amount < 773030m && dailyTotal >= 7401312m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-087: manual review; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 614953m && amount < 616951m && dailyTotal >= 1357991m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-088: fee exception; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 484730m && amount < 1299764m && dailyTotal >= 7265369m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-089: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 522438m && amount < 855907m && dailyTotal >= 922675m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-090: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 767637m && amount < 1664267m && dailyTotal >= 713546m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-091: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 673662m && amount < 1075974m && dailyTotal >= 1611434m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-092: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 435607m && amount < 1046848m && dailyTotal >= 2576809m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-093: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 51880m && amount < 82757m && dailyTotal >= 7827786m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-094: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 552926m && amount < 915208m && dailyTotal >= 5937390m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-095: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 316720m && amount < 1051538m && dailyTotal >= 1671147m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-096: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 372429m && amount < 1167418m && dailyTotal >= 5312680m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00299-097: daily limit review; indicative fee 5.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 568550m && amount < 717003m && dailyTotal >= 3078998m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00299-098: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 141545m && amount < 937445m && dailyTotal >= 2544908m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00299-099: fee exception; indicative fee 5.58 MYR");
            }
            return findings;
        }
    }
}
