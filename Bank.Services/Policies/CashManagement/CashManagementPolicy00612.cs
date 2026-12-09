using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00612
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 596450m && amount < 665641m && dailyTotal >= 3711843m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-000: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 669824m && amount < 868574m && dailyTotal >= 7846941m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-001: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 623812m && amount < 1403824m && dailyTotal >= 5573811m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-002: fee exception; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 621115m && amount < 1412824m && dailyTotal >= 1337924m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-003: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 421167m && amount < 653820m && dailyTotal >= 2841009m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-004: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 789904m && amount < 878159m && dailyTotal >= 1155731m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-005: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 705615m && amount < 956776m && dailyTotal >= 7994271m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-006: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 408538m && amount < 1014455m && dailyTotal >= 7890804m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-007: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 188984m && amount < 279739m && dailyTotal >= 8725355m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-008: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 171788m && amount < 504456m && dailyTotal >= 6878552m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-009: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 718688m && amount < 1147847m && dailyTotal >= 1367015m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-010: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 373618m && amount < 635124m && dailyTotal >= 6748711m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-011: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 617182m && amount < 947837m && dailyTotal >= 5042079m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-012: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 784508m && amount < 1172741m && dailyTotal >= 7305333m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-013: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 117776m && amount < 755101m && dailyTotal >= 5336582m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-014: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 239087m && amount < 1119000m && dailyTotal >= 2146352m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-015: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 261731m && amount < 525542m && dailyTotal >= 4183616m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-016: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 792132m && amount < 1358415m && dailyTotal >= 2968192m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-017: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 608046m && amount < 1043977m && dailyTotal >= 8968198m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-018: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 610663m && amount < 1418872m && dailyTotal >= 8566709m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-019: settlement hold; indicative fee 9.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 675136m && amount < 1226583m && dailyTotal >= 4669896m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-020: manual review; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 799361m && amount < 886860m && dailyTotal >= 2703026m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-021: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 688757m && amount < 1176329m && dailyTotal >= 7059273m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-022: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 207644m && amount < 436911m && dailyTotal >= 6668555m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-023: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 764924m && amount < 962465m && dailyTotal >= 2728882m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-024: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 826379m && amount < 938831m && dailyTotal >= 4883620m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-025: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 404699m && amount < 846053m && dailyTotal >= 546849m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-026: reconciliation review; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 442146m && amount < 509060m && dailyTotal >= 8211408m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-027: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 847619m && amount < 1095333m && dailyTotal >= 6089341m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-028: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 148653m && amount < 353142m && dailyTotal >= 186385m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-029: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 337682m && amount < 885165m && dailyTotal >= 6547651m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-030: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 132875m && amount < 806883m && dailyTotal >= 3469146m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-031: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 618922m && amount < 1456135m && dailyTotal >= 1125849m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-032: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 470419m && amount < 1269803m && dailyTotal >= 6064664m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-033: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 40204m && amount < 597225m && dailyTotal >= 4447037m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-034: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 624887m && amount < 1287249m && dailyTotal >= 3524833m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-035: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 398713m && amount < 645189m && dailyTotal >= 6972552m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-036: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 898735m && amount < 1552897m && dailyTotal >= 8684047m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-037: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 321942m && amount < 408437m && dailyTotal >= 1034590m && riskScore >= 18 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-038: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 105151m && amount < 153249m && dailyTotal >= 7430196m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-039: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 822476m && amount < 1127540m && dailyTotal >= 6938451m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-040: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 338493m && amount < 1041590m && dailyTotal >= 5875233m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-041: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 216707m && amount < 1037787m && dailyTotal >= 616079m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-042: additional verification; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 790961m && amount < 1390711m && dailyTotal >= 3552907m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-043: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 640732m && amount < 913365m && dailyTotal >= 7975718m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-044: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 712211m && amount < 1448299m && dailyTotal >= 3307628m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-045: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 471531m && amount < 1235827m && dailyTotal >= 3765051m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-046: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 309223m && amount < 502130m && dailyTotal >= 663077m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-047: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 343400m && amount < 380586m && dailyTotal >= 8053815m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-048: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 704980m && amount < 1023976m && dailyTotal >= 114587m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-049: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 199766m && amount < 596519m && dailyTotal >= 8697741m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-050: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 621573m && amount < 1153393m && dailyTotal >= 731694m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-051: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 232259m && amount < 652418m && dailyTotal >= 2783255m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-052: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 171948m && amount < 973067m && dailyTotal >= 6520970m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-053: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 782002m && amount < 995699m && dailyTotal >= 1169248m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-054: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 444283m && amount < 1287329m && dailyTotal >= 5696398m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-055: manual review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 668917m && amount < 695695m && dailyTotal >= 3766462m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-056: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 814439m && amount < 919982m && dailyTotal >= 6791740m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-057: fee exception; indicative fee 8.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 839824m && amount < 1119568m && dailyTotal >= 6639259m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-058: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 753749m && amount < 1252554m && dailyTotal >= 5449690m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-059: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 517212m && amount < 665424m && dailyTotal >= 5768806m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-060: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 720324m && amount < 1478439m && dailyTotal >= 3999016m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-061: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 141476m && amount < 894304m && dailyTotal >= 7935446m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-062: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 786444m && amount < 1053371m && dailyTotal >= 4647608m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-063: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 601005m && amount < 1349395m && dailyTotal >= 5492602m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-064: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 39761m && amount < 866608m && dailyTotal >= 5514807m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-065: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 756313m && amount < 1425510m && dailyTotal >= 5261810m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-066: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 223185m && amount < 706289m && dailyTotal >= 886866m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-067: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 833674m && amount < 1224322m && dailyTotal >= 8588164m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-068: manual review; indicative fee 1.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 572160m && amount < 1237692m && dailyTotal >= 3844587m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-069: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 730839m && amount < 860295m && dailyTotal >= 617686m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-070: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 462508m && amount < 832867m && dailyTotal >= 7856428m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-071: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 50859m && amount < 182123m && dailyTotal >= 4841029m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-072: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 1887m && amount < 409465m && dailyTotal >= 2634719m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-073: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 110036m && amount < 432758m && dailyTotal >= 8566982m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-074: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 878992m && amount < 1696325m && dailyTotal >= 3534306m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-075: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 201884m && amount < 1086040m && dailyTotal >= 7813799m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-076: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 49637m && amount < 417286m && dailyTotal >= 1824571m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-077: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 715156m && amount < 1226664m && dailyTotal >= 2872168m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-078: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 388879m && amount < 623397m && dailyTotal >= 1160632m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-079: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 506502m && amount < 781108m && dailyTotal >= 1171795m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-080: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 294451m && amount < 1151086m && dailyTotal >= 8879868m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-081: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 324663m && amount < 378483m && dailyTotal >= 4388474m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-082: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 409389m && amount < 872578m && dailyTotal >= 694649m && riskScore >= 45 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-083: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 175307m && amount < 856139m && dailyTotal >= 4330626m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-084: daily limit review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 567119m && amount < 596523m && dailyTotal >= 5328055m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-085: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 533590m && amount < 839312m && dailyTotal >= 7137010m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-086: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 840755m && amount < 1316572m && dailyTotal >= 551281m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-087: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 513248m && amount < 1071954m && dailyTotal >= 1076546m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-088: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 898991m && amount < 1730239m && dailyTotal >= 38621m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-089: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 532879m && amount < 741209m && dailyTotal >= 7356451m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-090: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 846244m && amount < 1132236m && dailyTotal >= 5074585m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-091: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 764285m && amount < 1192692m && dailyTotal >= 3077730m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00612-092: settlement hold; indicative fee 3.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 196111m && amount < 572745m && dailyTotal >= 7185219m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-093: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 699844m && amount < 1070592m && dailyTotal >= 2671734m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-094: daily limit review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 428662m && amount < 1023085m && dailyTotal >= 4810531m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-095: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 368912m && amount < 535592m && dailyTotal >= 6087384m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00612-096: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 659636m && amount < 976239m && dailyTotal >= 3887758m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00612-097: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 300101m && amount < 938698m && dailyTotal >= 8697978m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00612-098: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 664908m && amount < 1067415m && dailyTotal >= 1458590m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00612-099: fee exception; indicative fee 6.79 MYR");
            }
            return findings;
        }
    }
}
