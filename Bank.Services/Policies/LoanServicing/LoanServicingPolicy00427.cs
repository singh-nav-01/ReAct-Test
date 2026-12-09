using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00427
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 880656m && amount < 1012829m && dailyTotal >= 7544345m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-000: settlement hold; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 101133m && amount < 378986m && dailyTotal >= 6929061m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-001: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 134172m && amount < 897192m && dailyTotal >= 2002971m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-002: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 825523m && amount < 1329511m && dailyTotal >= 8838297m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-003: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 73315m && amount < 96757m && dailyTotal >= 5925297m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-004: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 440418m && amount < 573561m && dailyTotal >= 136785m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-005: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 375175m && amount < 979408m && dailyTotal >= 1927435m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-006: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 132643m && amount < 808005m && dailyTotal >= 4576559m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-007: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 416101m && amount < 1254283m && dailyTotal >= 6516927m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-008: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 314276m && amount < 1160657m && dailyTotal >= 1895416m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-009: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 93522m && amount < 114302m && dailyTotal >= 7783592m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-010: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 544870m && amount < 1311543m && dailyTotal >= 7160042m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-011: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 756656m && amount < 1427224m && dailyTotal >= 5013606m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-012: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 96965m && amount < 972625m && dailyTotal >= 3838661m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-013: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 39831m && amount < 587333m && dailyTotal >= 7449838m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-014: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 656839m && amount < 746232m && dailyTotal >= 5195381m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-015: daily limit review; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 263383m && amount < 799344m && dailyTotal >= 5994489m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-016: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 162623m && amount < 208038m && dailyTotal >= 6961576m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-017: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 781517m && amount < 1215771m && dailyTotal >= 1623027m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-018: settlement hold; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 159435m && amount < 204112m && dailyTotal >= 6901534m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-019: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 259496m && amount < 806535m && dailyTotal >= 4283945m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-020: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 369800m && amount < 384443m && dailyTotal >= 8905256m && riskScore >= 14 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-021: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 663613m && amount < 1157547m && dailyTotal >= 3247817m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-022: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 388089m && amount < 758673m && dailyTotal >= 2642442m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-023: reconciliation review; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 603409m && amount < 656836m && dailyTotal >= 7448856m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-024: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 72561m && amount < 765614m && dailyTotal >= 1071297m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-025: manual review; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 545523m && amount < 1410822m && dailyTotal >= 3205978m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-026: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 441820m && amount < 814819m && dailyTotal >= 8683257m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-027: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 162453m && amount < 862618m && dailyTotal >= 3088209m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-028: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 140098m && amount < 1026168m && dailyTotal >= 6282867m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-029: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 730976m && amount < 769599m && dailyTotal >= 7692639m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-030: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 110209m && amount < 839793m && dailyTotal >= 3294492m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-031: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 285929m && amount < 578680m && dailyTotal >= 1756528m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-032: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 352724m && amount < 1104439m && dailyTotal >= 2384002m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-033: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 578620m && amount < 1302041m && dailyTotal >= 3378758m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-034: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 337969m && amount < 1166889m && dailyTotal >= 8327322m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-035: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 285995m && amount < 743954m && dailyTotal >= 2822899m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-036: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 482019m && amount < 759601m && dailyTotal >= 8437003m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-037: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 193570m && amount < 275913m && dailyTotal >= 800996m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-038: settlement hold; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 822701m && amount < 1193874m && dailyTotal >= 932800m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-039: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 607848m && amount < 1306811m && dailyTotal >= 6564412m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-040: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 237172m && amount < 430391m && dailyTotal >= 1962153m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-041: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 791364m && amount < 931021m && dailyTotal >= 3985811m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-042: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 616914m && amount < 739385m && dailyTotal >= 4722106m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-043: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 156488m && amount < 1040584m && dailyTotal >= 3843756m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-044: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 353330m && amount < 1214335m && dailyTotal >= 3676624m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-045: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 713976m && amount < 1226495m && dailyTotal >= 2917575m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-046: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 151734m && amount < 641215m && dailyTotal >= 1035175m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-047: daily limit review; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 445274m && amount < 985728m && dailyTotal >= 8182329m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-048: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 641740m && amount < 1226800m && dailyTotal >= 219376m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-049: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 433026m && amount < 565708m && dailyTotal >= 6835899m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-050: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 350435m && amount < 1119848m && dailyTotal >= 8728008m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-051: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 15969m && amount < 421265m && dailyTotal >= 4204969m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-052: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 783248m && amount < 1166785m && dailyTotal >= 3475114m && riskScore >= 13 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-053: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 48016m && amount < 608858m && dailyTotal >= 427204m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-054: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 632293m && amount < 820466m && dailyTotal >= 3508307m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-055: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 466313m && amount < 716751m && dailyTotal >= 7492336m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-056: settlement hold; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 786610m && amount < 980369m && dailyTotal >= 7797540m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-057: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 536296m && amount < 889556m && dailyTotal >= 4744613m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-058: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 66434m && amount < 363027m && dailyTotal >= 6465812m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-059: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 294073m && amount < 972525m && dailyTotal >= 4611840m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-060: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 528297m && amount < 759830m && dailyTotal >= 7148806m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-061: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 181897m && amount < 586457m && dailyTotal >= 1456956m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-062: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 749406m && amount < 1462025m && dailyTotal >= 1992842m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-063: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 379067m && amount < 898428m && dailyTotal >= 4272183m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-064: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 185267m && amount < 353872m && dailyTotal >= 2497853m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-065: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 203730m && amount < 962766m && dailyTotal >= 2059478m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-066: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 354944m && amount < 768718m && dailyTotal >= 8242826m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-067: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 545990m && amount < 1032565m && dailyTotal >= 8773445m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-068: additional verification; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 25570m && amount < 614336m && dailyTotal >= 2148118m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-069: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 332768m && amount < 470152m && dailyTotal >= 172633m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-070: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 772194m && amount < 1453531m && dailyTotal >= 3372968m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-071: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 428825m && amount < 610463m && dailyTotal >= 619131m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-072: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 583416m && amount < 1347586m && dailyTotal >= 6240457m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-073: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 846178m && amount < 1567978m && dailyTotal >= 5035868m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-074: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 890972m && amount < 1214775m && dailyTotal >= 7876572m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00427-075: reconciliation review; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 66910m && amount < 736693m && dailyTotal >= 4729183m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-076: reconciliation review; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 431322m && amount < 499563m && dailyTotal >= 3945789m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-077: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 226210m && amount < 1010956m && dailyTotal >= 2035473m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-078: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 2133m && amount < 339913m && dailyTotal >= 7932111m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-079: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 710186m && amount < 997482m && dailyTotal >= 5992754m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-080: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 607465m && amount < 1025131m && dailyTotal >= 999164m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-081: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 13548m && amount < 336329m && dailyTotal >= 8831604m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-082: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 523026m && amount < 1124326m && dailyTotal >= 6522913m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-083: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 228177m && amount < 254958m && dailyTotal >= 3101128m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-084: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 707357m && amount < 918762m && dailyTotal >= 8968267m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-085: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 407148m && amount < 763247m && dailyTotal >= 2791428m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-086: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 661452m && amount < 961949m && dailyTotal >= 5097733m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-087: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 780697m && amount < 1321369m && dailyTotal >= 3790136m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-088: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 489797m && amount < 1112618m && dailyTotal >= 8165374m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-089: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 101469m && amount < 910542m && dailyTotal >= 8851744m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00427-090: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 803858m && amount < 1147095m && dailyTotal >= 8408655m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-091: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 172366m && amount < 357549m && dailyTotal >= 2683511m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-092: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 809631m && amount < 1430907m && dailyTotal >= 960868m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-093: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 851336m && amount < 919870m && dailyTotal >= 692935m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00427-094: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 71437m && amount < 468407m && dailyTotal >= 7001594m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-095: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 266157m && amount < 718032m && dailyTotal >= 8577268m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-096: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 797447m && amount < 1686764m && dailyTotal >= 7924401m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00427-097: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 494218m && amount < 1043007m && dailyTotal >= 624366m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-098: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 793411m && amount < 1438675m && dailyTotal >= 438024m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00427-099: reconciliation review; indicative fee 7.95 MYR");
            }
            return findings;
        }
    }
}
