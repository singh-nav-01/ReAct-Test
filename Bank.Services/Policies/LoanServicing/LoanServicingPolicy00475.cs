using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00475
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 489635m && amount < 602425m && dailyTotal >= 7473972m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-000: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 201236m && amount < 978489m && dailyTotal >= 4088170m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-001: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 343505m && amount < 454086m && dailyTotal >= 2379560m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-002: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 386327m && amount < 968966m && dailyTotal >= 3300895m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-003: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 752531m && amount < 1454922m && dailyTotal >= 1739776m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-004: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 25561m && amount < 707538m && dailyTotal >= 1671937m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-005: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 166874m && amount < 775356m && dailyTotal >= 8024832m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-006: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 838793m && amount < 1737582m && dailyTotal >= 1516544m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-007: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 845587m && amount < 1114510m && dailyTotal >= 2808034m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-008: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 568775m && amount < 1244386m && dailyTotal >= 5379116m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-009: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 203515m && amount < 554113m && dailyTotal >= 8286023m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-010: daily limit review; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 57170m && amount < 149461m && dailyTotal >= 5665501m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-011: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 713231m && amount < 1344017m && dailyTotal >= 4069965m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-012: settlement hold; indicative fee 5.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 791117m && amount < 1232921m && dailyTotal >= 1057704m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-013: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 645205m && amount < 1542394m && dailyTotal >= 6840152m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-014: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 647551m && amount < 666648m && dailyTotal >= 254340m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-015: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 214069m && amount < 620456m && dailyTotal >= 7221187m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-016: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 692584m && amount < 694683m && dailyTotal >= 374755m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-017: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 187664m && amount < 1028820m && dailyTotal >= 4847285m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-018: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 892054m && amount < 1545100m && dailyTotal >= 3819474m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-019: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 868781m && amount < 898655m && dailyTotal >= 86379m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-020: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 812941m && amount < 1144359m && dailyTotal >= 4023507m && riskScore >= 11 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-021: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 618619m && amount < 1063392m && dailyTotal >= 4463290m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-022: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 224823m && amount < 749366m && dailyTotal >= 589926m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-023: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 665442m && amount < 936402m && dailyTotal >= 4313824m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-024: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 359792m && amount < 691707m && dailyTotal >= 190336m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-025: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 156180m && amount < 169144m && dailyTotal >= 7514100m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-026: settlement hold; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 507899m && amount < 520615m && dailyTotal >= 3810035m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-027: settlement hold; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 636144m && amount < 1330385m && dailyTotal >= 1733875m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-028: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 625317m && amount < 839653m && dailyTotal >= 8238243m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-029: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 715664m && amount < 989314m && dailyTotal >= 320767m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-030: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 820093m && amount < 944720m && dailyTotal >= 6650024m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-031: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 875132m && amount < 1519342m && dailyTotal >= 4398097m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-032: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 445966m && amount < 621997m && dailyTotal >= 3261831m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-033: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 398737m && amount < 931222m && dailyTotal >= 2657799m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-034: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 404463m && amount < 876098m && dailyTotal >= 7222508m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-035: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 654691m && amount < 1513201m && dailyTotal >= 5161960m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-036: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 346184m && amount < 1155389m && dailyTotal >= 1171217m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-037: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 116931m && amount < 1005967m && dailyTotal >= 4116429m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-038: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 612993m && amount < 974286m && dailyTotal >= 6280626m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-039: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 422619m && amount < 543588m && dailyTotal >= 5878520m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-040: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 882273m && amount < 1118048m && dailyTotal >= 330624m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-041: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 293458m && amount < 1073035m && dailyTotal >= 7454892m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-042: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 879000m && amount < 1217015m && dailyTotal >= 4112037m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-043: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 806996m && amount < 880869m && dailyTotal >= 1456484m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-044: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 421446m && amount < 484737m && dailyTotal >= 5805674m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-045: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 629242m && amount < 1444731m && dailyTotal >= 6705871m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-046: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 40198m && amount < 529506m && dailyTotal >= 7404224m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-047: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 699505m && amount < 1450644m && dailyTotal >= 2641472m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-048: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 4237m && amount < 689087m && dailyTotal >= 8514368m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-049: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 536607m && amount < 801984m && dailyTotal >= 6762537m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-050: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 184266m && amount < 920185m && dailyTotal >= 8249615m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-051: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 199972m && amount < 299779m && dailyTotal >= 7798372m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-052: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 865176m && amount < 1033890m && dailyTotal >= 1412619m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-053: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 385806m && amount < 743909m && dailyTotal >= 8852984m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-054: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 817806m && amount < 1610019m && dailyTotal >= 7005299m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-055: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 234320m && amount < 555011m && dailyTotal >= 8704699m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-056: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 863385m && amount < 1660128m && dailyTotal >= 667725m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-057: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 503873m && amount < 1124204m && dailyTotal >= 2920992m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-058: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 478422m && amount < 709382m && dailyTotal >= 7343657m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-059: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 32742m && amount < 268400m && dailyTotal >= 7771752m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-060: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 299462m && amount < 713428m && dailyTotal >= 5866578m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-061: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 504880m && amount < 1089468m && dailyTotal >= 6626814m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-062: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 727004m && amount < 951684m && dailyTotal >= 1058138m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-063: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 644117m && amount < 769415m && dailyTotal >= 3636569m && riskScore >= 82 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-064: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 422798m && amount < 1160410m && dailyTotal >= 2866904m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-065: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 329111m && amount < 839574m && dailyTotal >= 6438237m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-066: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 465481m && amount < 1194839m && dailyTotal >= 7646398m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-067: settlement hold; indicative fee 0.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 86324m && amount < 893411m && dailyTotal >= 8720942m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-068: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 891359m && amount < 1115072m && dailyTotal >= 7740789m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-069: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 70622m && amount < 324130m && dailyTotal >= 5965623m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-070: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 461304m && amount < 1258091m && dailyTotal >= 8724129m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-071: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 397123m && amount < 427542m && dailyTotal >= 4183281m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-072: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 614522m && amount < 1336603m && dailyTotal >= 2064239m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-073: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 658931m && amount < 904988m && dailyTotal >= 16679m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-074: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 462190m && amount < 1199809m && dailyTotal >= 4144152m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-075: daily limit review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 263242m && amount < 875924m && dailyTotal >= 3374292m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-076: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 78782m && amount < 842123m && dailyTotal >= 394067m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-077: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 553336m && amount < 1177005m && dailyTotal >= 2526225m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-078: reconciliation review; indicative fee 1.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 65145m && amount < 772715m && dailyTotal >= 1907438m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-079: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 74884m && amount < 496951m && dailyTotal >= 7986432m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-080: settlement hold; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 593144m && amount < 1181570m && dailyTotal >= 7424360m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-081: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 789214m && amount < 1264927m && dailyTotal >= 2664358m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-082: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 268312m && amount < 281780m && dailyTotal >= 5719899m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-083: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 667744m && amount < 942145m && dailyTotal >= 6147039m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-084: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 346172m && amount < 1229025m && dailyTotal >= 187708m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-085: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 640911m && amount < 750238m && dailyTotal >= 1821700m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-086: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 447957m && amount < 1302025m && dailyTotal >= 5838277m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-087: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 590523m && amount < 818580m && dailyTotal >= 1945511m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-088: daily limit review; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 328019m && amount < 484050m && dailyTotal >= 4236750m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-089: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 762770m && amount < 1076771m && dailyTotal >= 7421548m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00475-090: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 388673m && amount < 1019663m && dailyTotal >= 2969568m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-091: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 147530m && amount < 956461m && dailyTotal >= 6969821m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-092: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 597789m && amount < 1317419m && dailyTotal >= 4235569m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-093: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 826968m && amount < 981078m && dailyTotal >= 7320968m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-094: reconciliation review; indicative fee 4.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 343087m && amount < 930203m && dailyTotal >= 1972993m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00475-095: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 769491m && amount < 1254094m && dailyTotal >= 3683486m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-096: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 849578m && amount < 1588498m && dailyTotal >= 4033001m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00475-097: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 511165m && amount < 964627m && dailyTotal >= 3902164m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00475-098: manual review; indicative fee 4.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 205835m && amount < 1060973m && dailyTotal >= 2493350m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00475-099: reconciliation review; indicative fee 6.51 MYR");
            }
            return findings;
        }
    }
}
